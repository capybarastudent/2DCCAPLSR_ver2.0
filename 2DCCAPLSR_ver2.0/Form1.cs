using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MathNet.Numerics.LinearAlgebra.Double;

namespace _2DCCAPLSR_ver2._0
{
    public partial class Form1 : Form
    {
        private List<List<List<double>>> X; 
        private List<List<List<double>>> Y; 
        private List<Bitmap> originalPhotos; // для отображения
        private List<Bitmap> originalSketches;

        private List<List<List<double>>> X_humans; // люди
        private List<List<List<double>>> Y_dogs;   // собаки
        private List<Bitmap> originalHumans;
        private List<Bitmap> originalDogs;
        private TwoDimensionalPLSResult plsResult;
        private int selectedIndexPLS = 0;

        // Результаты алгоритмов
        private TwoDimensionalCCAResult cascadeResult;
        private TwoDimensionalCCAResult parallelResult;

        private int selectedIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // Навигация
        private void Navigate(int delta, bool isCascade) //смена индекса для CCA
        {
            if (X == null) return;
            int newIndex = selectedIndex + delta;
            if (newIndex >= 0 && newIndex < X.Count)
            {
                selectedIndex = newIndex;
                if (isCascade)
                {
                    cmbPairCascade.SelectedIndex = selectedIndex;
                }
                else
                {
                    cmbPairParallel.SelectedIndex = selectedIndex;
                }
                UpdateDisplay(isCascade);
            }
        }

        private List<List<double>> ReconstructXFromY( //метод проецирующий Y в пространство для Y, но реконструюрующий как X
            List<List<double>> Y_mat,
            List<List<double>> U, List<List<double>> V,
            List<List<double>> W, List<List<double>> Z)
        {
            var Y = Y_mat.ToMathNetMatrix();
            var Umat = U.ToMathNetMatrix();
            var Vmat = V.ToMathNetMatrix();
            var Wmat = W.ToMathNetMatrix();
            var Zmat = Z.ToMathNetMatrix();

            var P_Y = Wmat.Transpose() * Y * Zmat;
            var X_recon = Umat * P_Y * Vmat.Transpose();
            return X_recon.ToListMatrix();
        }

        private List<List<double>> ReconstructYFromX(//обратный метод проецирующий X в пространство для X, но реконструюрующий как Y
            List<List<double>> X_mat,
            List<List<double>> W, List<List<double>> Z,
            List<List<double>> U, List<List<double>> V)
        {
            var X = X_mat.ToMathNetMatrix();
            var Wmat = W.ToMathNetMatrix();
            var Zmat = Z.ToMathNetMatrix();
            var Umat = U.ToMathNetMatrix();
            var Vmat = V.ToMathNetMatrix();

            var P_X = Umat.Transpose() * X * Vmat;
            var Y_recon = Wmat * P_X * Zmat.Transpose();
            return Y_recon.ToListMatrix();
        }


        // Загрузка изображений
        private void BtnLoadImages_Click(object sender, EventArgs e) //обработчик события для кнопки загрузки изображений photos и sketches для ССА
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Выберите папку, содержащую подпапки photos и sketches";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LoadImagesFromFolderPhotosForCCA(fbd.SelectedPath);
                }
            }
        }
        private void BtnLoadDataPLS_Click(object sender, EventArgs e)//обработчик события для кнопки загрузки изображений dogs и humans для PLS
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Выберите папку, содержащую подпапки dogs и humns";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LoadDataDogsForPLS(fbd.SelectedPath);
                }
            }
        }

        private void LoadImagesFromFolderPhotosForCCA(string rootPath) //метод для загрузки изображений из папок photos+sketches и приведение к общему размеру
        {
            string photosPath = System.IO.Path.Combine(rootPath, "photos");
            string sketchesPath = System.IO.Path.Combine(rootPath, "sketches");

            if (!System.IO.Directory.Exists(photosPath) || !System.IO.Directory.Exists(sketchesPath))
            {
                MessageBox.Show("Папки photos и/или sketches не найдены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var photoFiles = System.IO.Directory.GetFiles(photosPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var sketchFiles = System.IO.Directory.GetFiles(sketchesPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var commonNames = photoFiles.Keys.Intersect(sketchFiles.Keys).OrderBy(n => n).ToList();
            if (commonNames.Count == 0)
            {
                MessageBox.Show("Не найдено пар изображений с одинаковыми именами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            originalPhotos = new List<Bitmap>();
            originalSketches = new List<Bitmap>();
            var loadedPhotos = new List<List<List<double>>>();
            var loadedSketches = new List<List<List<double>>>();

            // Первый проход для определения минимальных размеров
            int minWidth = int.MaxValue, minHeight = int.MaxValue;
            foreach (var name in commonNames)
            {
                using (var bmpPhoto = new Bitmap(photoFiles[name]))
                using (var bmpSketch = new Bitmap(sketchFiles[name]))
                {
                    minWidth = Math.Min(minWidth, Math.Min(bmpPhoto.Width, bmpSketch.Width));
                    minHeight = Math.Min(minHeight, Math.Min(bmpPhoto.Height, bmpSketch.Height));
                }
            }

            // Второй проход: загрузка и масштабирование по минимальным размерам найденым выше
            foreach (var name in commonNames)
            {
                using (var bmpPhoto = new Bitmap(photoFiles[name]))
                using (var bmpSketch = new Bitmap(sketchFiles[name]))
                {
                    var resizedPhoto = ResizeImage(bmpPhoto, minWidth, minHeight);
                    var resizedSketch = ResizeImage(bmpSketch, minWidth, minHeight);
                    originalPhotos.Add(resizedPhoto);
                    originalSketches.Add(resizedSketch);
                    loadedPhotos.Add(BitmapToMatrix(resizedPhoto));
                    loadedSketches.Add(BitmapToMatrix(resizedSketch));
                }
            }

            X = loadedPhotos;
            Y = loadedSketches;

            // Заполнение комбобоксов
            cmbPairCascade.Items.Clear();
            cmbPairParallel.Items.Clear();
            foreach (var name in commonNames)
            {
                cmbPairCascade.Items.Add(name);
                cmbPairParallel.Items.Add(name);
            }
            if (commonNames.Count > 0)
            {
                selectedIndex = 0;
                cmbPairCascade.SelectedIndex = 0;
                cmbPairParallel.SelectedIndex = 0;
            }

            lblStatus.Text = $"Загружено пар: {commonNames.Count}. Размер изображений: {minWidth}x{minHeight}";
            UpdateDisplay(true);
            UpdateDisplay(false);
        }

        private void LoadImagesFromFolderDogsForCCA(string rootPath) // тот же метод загрузки изображений для CCA, но для собак и людей
        {
            string photosPath = System.IO.Path.Combine(rootPath, "humans");
            string sketchesPath = System.IO.Path.Combine(rootPath, "dogs");

            if (!System.IO.Directory.Exists(photosPath) || !System.IO.Directory.Exists(sketchesPath))
            {
                MessageBox.Show("Папки humans и/или dogs не найдены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var photoFiles = System.IO.Directory.GetFiles(photosPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var sketchFiles = System.IO.Directory.GetFiles(sketchesPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var commonNames = photoFiles.Keys.Intersect(sketchFiles.Keys).OrderBy(n => n).ToList();
            if (commonNames.Count == 0)
            {
                MessageBox.Show("Не найдено пар изображений с одинаковыми именами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            originalPhotos = new List<Bitmap>();
            originalSketches = new List<Bitmap>();
            var loadedPhotos = new List<List<List<double>>>();
            var loadedSketches = new List<List<List<double>>>();

            // Первый проход для определения минимальных размеров
            int minWidth = int.MaxValue, minHeight = int.MaxValue;
            foreach (var name in commonNames)
            {
                using (var bmpPhoto = new Bitmap(photoFiles[name]))
                using (var bmpSketch = new Bitmap(sketchFiles[name]))
                {
                    minWidth = Math.Min(minWidth, Math.Min(bmpPhoto.Width, bmpSketch.Width));
                    minHeight = Math.Min(minHeight, Math.Min(bmpPhoto.Height, bmpSketch.Height));
                }
            }

            // Второй проход: загрузка и масштабирование
            foreach (var name in commonNames)
            {
                using (var bmpPhoto = new Bitmap(photoFiles[name]))
                using (var bmpSketch = new Bitmap(sketchFiles[name]))
                {
                    var resizedPhoto = ResizeImage(bmpPhoto, minWidth, minHeight);
                    var resizedSketch = ResizeImage(bmpSketch, minWidth, minHeight);
                    originalPhotos.Add(resizedPhoto);
                    originalSketches.Add(resizedSketch);
                    loadedPhotos.Add(BitmapToMatrix(resizedPhoto));
                    loadedSketches.Add(BitmapToMatrix(resizedSketch));
                }
            }

            X = loadedPhotos;
            Y = loadedSketches;

            // Заполнение комбобоксов
            cmbPairCascade.Items.Clear();
            cmbPairParallel.Items.Clear();
            foreach (var name in commonNames)
            {
                cmbPairCascade.Items.Add(name);
                cmbPairParallel.Items.Add(name);
            }
            if (commonNames.Count > 0)
            {
                selectedIndex = 0;
                cmbPairCascade.SelectedIndex = 0;
                cmbPairParallel.SelectedIndex = 0;
            }

            lblStatus.Text = $"Загружено пар: {commonNames.Count}. Размер изображений: {minWidth}x{minHeight}";
            UpdateDisplay(true);
            UpdateDisplay(false);
        }




        private void LoadDataDogsForPLS(string rootPath) //загрузка изображний для PLS собаки и люди
        {
            string humansPath = System.IO.Path.Combine(rootPath, "humans");
            string dogsPath = System.IO.Path.Combine(rootPath, "dogs");

            if (!System.IO.Directory.Exists(humansPath) || !System.IO.Directory.Exists(dogsPath))
            {
                MessageBox.Show("Папки humans и/или dogs не найдены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var humanFiles = System.IO.Directory.GetFiles(humansPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var dogFiles = System.IO.Directory.GetFiles(dogsPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var commonNames = humanFiles.Keys.Intersect(dogFiles.Keys).OrderBy(n => n).ToList();
            if (commonNames.Count == 0)
            {
                MessageBox.Show("Не найдено пар изображений с одинаковыми именами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            originalHumans = new List<Bitmap>();
            originalDogs = new List<Bitmap>();
            var loadedHumans = new List<List<List<double>>>();
            var loadedDogs = new List<List<List<double>>>();

            // Первый проход для определения минимальных размеров
            int minWidth = int.MaxValue, minHeight = int.MaxValue;
            foreach (var name in commonNames)
            {
                using (var bmpHuman = new Bitmap(humanFiles[name]))
                using (var bmpDog = new Bitmap(dogFiles[name]))
                {
                    minWidth = Math.Min(minWidth, Math.Min(bmpHuman.Width, bmpDog.Width));
                    minHeight = Math.Min(minHeight, Math.Min(bmpHuman.Height, bmpDog.Height));
                }
            }

            // Второй проход: загрузка и масштабирование
            foreach (var name in commonNames)
            {
                using (var bmpHuman = new Bitmap(humanFiles[name]))
                using (var bmpDog = new Bitmap(dogFiles[name]))
                {
                    var resizedHuman = ResizeImage(bmpHuman, minWidth, minHeight);
                    var resizedDog = ResizeImage(bmpDog, minWidth, minHeight);
                    originalHumans.Add(resizedHuman);
                    originalDogs.Add(resizedDog);
                    loadedHumans.Add(BitmapToMatrix(resizedHuman));
                    loadedDogs.Add(BitmapToMatrix(resizedDog));
                }
            }

            X_humans = loadedHumans;
            Y_dogs = loadedDogs;

            // Заполнение комбобокса
            cmbPairPLS.Items.Clear();
            foreach (var name in commonNames)
                cmbPairPLS.Items.Add(name);

            if (commonNames.Count > 0)
            {
                selectedIndexPLS = 0;
                cmbPairPLS.SelectedIndex = 0;
            }

            lblStatus.Text = $"Загружено пар: {commonNames.Count}. Размер изображений: {minWidth}x{minHeight}";
            UpdateDisplayPLS();
        }

        private void LoadDataPhotosForPLS(string rootPath) // загрузка изображений для PLS фото и скетчи
        {
            string humansPath = System.IO.Path.Combine(rootPath, "photos");
            string dogsPath = System.IO.Path.Combine(rootPath, "sketches");

            if (!System.IO.Directory.Exists(humansPath) || !System.IO.Directory.Exists(dogsPath))
            {
                MessageBox.Show("Папки photos и/или sketches не найдены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var humanFiles = System.IO.Directory.GetFiles(humansPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var dogFiles = System.IO.Directory.GetFiles(dogsPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(f => System.IO.Path.GetFileNameWithoutExtension(f), f => f);

            var commonNames = humanFiles.Keys.Intersect(dogFiles.Keys).OrderBy(n => n).ToList();
            if (commonNames.Count == 0)
            {
                MessageBox.Show("Не найдено пар изображений с одинаковыми именами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            originalHumans = new List<Bitmap>();
            originalDogs = new List<Bitmap>();
            var loadedHumans = new List<List<List<double>>>();
            var loadedDogs = new List<List<List<double>>>();

            // Первый проход для определения минимальных размеров
            int minWidth = int.MaxValue, minHeight = int.MaxValue;
            foreach (var name in commonNames)
            {
                using (var bmpHuman = new Bitmap(humanFiles[name]))
                using (var bmpDog = new Bitmap(dogFiles[name]))
                {
                    minWidth = Math.Min(minWidth, Math.Min(bmpHuman.Width, bmpDog.Width));
                    minHeight = Math.Min(minHeight, Math.Min(bmpHuman.Height, bmpDog.Height));
                }
            }

            // Второй проход: загрузка и масштабирование
            foreach (var name in commonNames)
            {
                using (var bmpHuman = new Bitmap(humanFiles[name]))
                using (var bmpDog = new Bitmap(dogFiles[name]))
                {
                    var resizedHuman = ResizeImage(bmpHuman, minWidth, minHeight);
                    var resizedDog = ResizeImage(bmpDog, minWidth, minHeight);
                    originalHumans.Add(resizedHuman);
                    originalDogs.Add(resizedDog);
                    loadedHumans.Add(BitmapToMatrix(resizedHuman));
                    loadedDogs.Add(BitmapToMatrix(resizedDog));
                }
            }

            X_humans = loadedHumans;
            Y_dogs = loadedDogs;

            // Заполнение комбобокса
            cmbPairPLS.Items.Clear();
            foreach (var name in commonNames)
                cmbPairPLS.Items.Add(name);

            if (commonNames.Count > 0)
            {
                selectedIndexPLS = 0;
                cmbPairPLS.SelectedIndex = 0;
            }

            lblStatus.Text = $"Загружено пар: {commonNames.Count}. Размер изображений: {minWidth}x{minHeight}";
            UpdateDisplayPLS();
        }

        private void BtnRunPLS_Click(object sender, EventArgs e)
        {
            if (X_humans == null || Y_dogs == null)
            {
                MessageBox.Show("Сначала загрузите изображения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int comp = (int)numComponentsPLS.Value;

            try
            {
                lblStatus.Text = "Выполняется 2DPLS...";
                var pls = new TwoDimensionalPLS();
                plsResult = pls.Fit(X_humans, Y_dogs, comp, comp);
                lblStatus.Text = "2DPLS готово.";
                UpdateDisplayPLS();
                DrawEigenvaluesAndVectorsPLS();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении PLS: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка выполнения PLS.";
            }
        }


        private void DrawEigenvaluesAndVectorsPLS()//метод рисиующий графики компонент собственных значений и график собственных векторов
        {
            if (plsResult == null) return;

            // Собственные значения
            chartEigenvaluesPLS.Series[0].Points.Clear();
            for (int i = 0; i < plsResult.XRowEigenvalues.Count; i++)
                chartEigenvaluesPLS.Series[0].Points.AddXY(i + 1, plsResult.XRowEigenvalues[i]);

            // Собственные векторы (первые 3)
            chartEigenvectorsPLS.Series.Clear();
            if (plsResult.XRowEigenvectors != null && plsResult.XRowEigenvectors.Count > 0)
            {
                int numToShow = Math.Min(3, plsResult.XRowEigenvectors.Count);
                for (int k = 0; k < numToShow; k++)
                {
                    var series = new Series($"Вектор {k + 1}") { ChartType = SeriesChartType.Line };
                    var vec = plsResult.XRowEigenvectors[k];
                    for (int i = 0; i < vec.Count; i++)
                        series.Points.AddXY(i, vec[i][0]);
                    chartEigenvectorsPLS.Series.Add(series);
                }
            }
        }

        private void BtnShowProjPLS_Click(object sender, EventArgs e) // обработчик кнопки, показывает проекции изображений превращенных в векторы
            //чтобы можно было отследить корреляцию
        {
            if (plsResult == null || selectedIndexPLS >= plsResult.XProjections.Count) return;

            var projX = plsResult.XProjections[selectedIndexPLS];
            var projY = plsResult.YProjections[selectedIndexPLS];

            var vectorX = Flatten(projX);
            var vectorY = Flatten(projY);

            chartProjectionPLS.Series.Clear();
            var seriesX = new Series("Проекция X (человек)") { ChartType = SeriesChartType.Line };
            for (int i = 0; i < vectorX.Count; i++)
                seriesX.Points.AddXY(i, vectorX[i]);
            chartProjectionPLS.Series.Add(seriesX);

            var seriesY = new Series("Проекция Y (собака)") { ChartType = SeriesChartType.Line };
            for (int i = 0; i < vectorY.Count; i++)
                seriesY.Points.AddXY(i, vectorY[i]);
            chartProjectionPLS.Series.Add(seriesY);
        }

        private void BtnPrevPLS_Click(object sender, EventArgs e) // обработчики кнопок для PLS, смена изображения и обновление дисплея
        {
            if (X_humans == null) return;
            selectedIndexPLS--;
            if (selectedIndexPLS < 0) selectedIndexPLS = X_humans.Count - 1;
            cmbPairPLS.SelectedIndex = selectedIndexPLS;
            UpdateDisplayPLS();
        }

        private void BtnNextPLS_Click(object sender, EventArgs e)
        {
            if (X_humans == null) return;
            selectedIndexPLS++;
            if (selectedIndexPLS >= X_humans.Count) selectedIndexPLS = 0;
            cmbPairPLS.SelectedIndex = selectedIndexPLS;
            UpdateDisplayPLS();
        }

        private void CmbPairPLS_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPairPLS.SelectedIndex >= 0)
                selectedIndexPLS = cmbPairPLS.SelectedIndex;
            UpdateDisplayPLS();
        }


        private List<List<double>> ReconstructImagePLS(List<List<double>> original, List<List<double>> A, List<List<double>> B)//метод реконструкции
            //сначала проецируем в пространство матриц A B, далее проекцию умножаем наоборот, чтобы вернуть ей прежнеий размер
        {
            var mat = original.ToMathNetMatrix();
            var A_mat = A.ToMathNetMatrix();
            var B_mat = B.ToMathNetMatrix();
            // Проекция: P = A' * X * B
            var P = A_mat.Transpose() * mat * B_mat;
            // Реконструкция: X_recon = A * P * B'
            var recon = A_mat * P * B_mat.Transpose();
            return recon.ToListMatrix();
        }

        private void UpdateDisplayPLS()//метод обновления изображений и лейблов для страницы PLS
        {
            if (plsResult == null || selectedIndexPLS >= X_humans.Count) return;

            var origHuman = originalHumans[selectedIndexPLS];
            var origDog = originalDogs[selectedIndexPLS];

            double origCorr = MatrixHelper.Correlation(X_humans[selectedIndexPLS], Y_dogs[selectedIndexPLS]);

            // Реконструкция: человека в собаку (и наоборот)
            var reconHuman = ReconstructImagePLS(X_humans[selectedIndexPLS], plsResult.XRowTransform, plsResult.XColTransform);
            var reconDog = ReconstructImagePLS(Y_dogs[selectedIndexPLS], plsResult.YRowTransform, plsResult.YColTransform);

            var projX = plsResult.XProjections[selectedIndexPLS];
            var projY = plsResult.YProjections[selectedIndexPLS];
            double projCorr = MatrixHelper.Correlation(Flatten(projX), Flatten(projY));

            picOrigHumans.Image = origHuman;
            picOrigDogs.Image = origDog;
            picRecHumans.Image = MatrixToBitmap(reconHuman);
            picRecDogs.Image = MatrixToBitmap(reconDog);

            lblCorrOriginalPLS.Text = $"Корреляция исходных: {origCorr:F4}";
            lblCorrProjPLS.Text = $"Корреляция проекций: {projCorr:F4}";
            
            var reconHumanFromDog = ReconstructXFromY(Y_dogs[selectedIndexPLS],
                plsResult.XRowTransform, plsResult.XColTransform,
                plsResult.YRowTransform, plsResult.YColTransform);
            var reconDogFromHuman = ReconstructYFromX(X_humans[selectedIndexPLS],
                plsResult.YRowTransform, plsResult.YColTransform,
                plsResult.XRowTransform, plsResult.XColTransform);

            picRecHumanFromDog.Image = MatrixToBitmap(reconHumanFromDog);
            picRecDogFromHuman.Image = MatrixToBitmap(reconDogFromHuman);

            double corrHumanFromDog = MatrixHelper.Correlation(reconHumanFromDog, X_humans[selectedIndexPLS]);
            double corrDogFromHuman = MatrixHelper.Correlation(reconDogFromHuman, Y_dogs[selectedIndexPLS]);

            lblCorrHumanFromDog.Text = $"Человек из собаки: {corrHumanFromDog:F4}";
            lblCorrDogFromHuman.Text = $"Собака из человека: {corrDogFromHuman:F4}";
        }


        private Bitmap ResizeImage(Bitmap source, int width, int height) //метод меняющий разрешение изображения (вниз)
        {
            var result = new Bitmap(width, height);
            using (var g = Graphics.FromImage(result))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;//сжимает изображения в самом высоком качестве
                g.DrawImage(source, 0, 0, width, height);
            }
            return result;
        }

        private List<List<double>> BitmapToMatrix(Bitmap bmp)//преобразование изображения в grayscale с более точными коэффициентами
        {
            int rows = bmp.Height;
            int cols = bmp.Width;
            var matrix = new List<List<double>>(rows);
            for (int i = 0; i < rows; i++)
            {
                var row = new List<double>(cols);
                for (int j = 0; j < cols; j++)
                {
                    Color c = bmp.GetPixel(j, i);
                    double gray = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                    row.Add(gray / 255.0);
                }
                matrix.Add(row);
            }
            return matrix;
        }
        private List<List<double>> ReconstructCentered(
    List<List<double>> original,
    List<List<double>> mean,
    List<List<double>> A,   // U для X или W для Y
    List<List<double>> B)   // V для X или Z для Y
        {
            // Центрируем
            var centered = original.ToMathNetMatrix() - mean.ToMathNetMatrix(); // нужно реализовать вычитание
                                                                  // Проекция
            var proj = A.ToMathNetMatrix().Transpose() * centered * B.ToMathNetMatrix();
            // Восстановление центрированного
            var reconCentered = A.ToMathNetMatrix() * proj * B.ToMathNetMatrix().Transpose();
            // Добавляем среднее
            var recon = (reconCentered + mean.ToMathNetMatrix()).ToListMatrix();
            return recon;
        }

        private Bitmap MatrixToBitmap(List<List<double>> matrix)//преобразование матрицы grayscale обратно в изображение
        {
            int rows = matrix.Count;
            int cols = matrix[0].Count;
            var bmp = new Bitmap(cols, rows);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    byte val = (byte)(Math.Max(0, Math.Min(1, matrix[i][j])) * 255);
                    bmp.SetPixel(j, i, Color.FromArgb(val, val, val));
                }
            }
            return bmp;
        }

        private void BtnRun_Click(object sender, EventArgs e) //запуск 2DССА
        {
            if (X == null || Y == null)
            {
                MessageBox.Show("Сначала загрузите изображения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int comp = (int)numComponents.Value;

            try
            {
                lblStatus.Text = "Выполняется каскадный 2DCCA...";
                var cascade = new TwoDimensionalCCA();
                cascadeResult = cascade.Fit(X, Y, comp, comp);
                lblStatus.Text = "Выполняется параллельный 2DCCA...";
                var parallel = new ParallelTwoDimensionalCCA();
                parallelResult = parallel.Fit(X, Y, comp, comp);
                lblStatus.Text = "Готово.";
                UpdateDisplay(true);
                UpdateDisplay(false);
                DrawEigenvaluesAndVectors(true);
                DrawEigenvaluesAndVectors(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка выполнения.";
            }
        }

        private void SetupChart(Chart chart, string titleX, string titleY, bool hasLegend = true)//метод задающи легенду для графика
        {
            chart.ChartAreas[0].AxisX.Title = titleX;
            chart.ChartAreas[0].AxisY.Title = titleY;
            if (hasLegend)
                chart.Legends.Add(new Legend());
        }

        // Обновление отображения для выбранной вкладки
        private void UpdateDisplay(bool isCascade)
        {
            if (X == null) return;

            var result = isCascade ? cascadeResult : parallelResult;
            if (result == null || selectedIndex >= X.Count) return;

            var origPhoto = originalPhotos[selectedIndex];
            var origSketch = originalSketches[selectedIndex];

            double origCorr = MatrixHelper.Correlation(X[selectedIndex], Y[selectedIndex]);
            var X_approx = ReconstructCentered(X[selectedIndex], result.MeanX, result.XRowTransform, result.XColTransform);
            var Y_approx = ReconstructCentered(Y[selectedIndex], result.MeanY, result.YRowTransform, result.YColTransform);
            //var X_fromY = ReconstructImage(X[selectedIndex], result.YRowTransform, result.YColTransform);
            //var Y_fromX = ReconstructImage(Y[selectedIndex], result.XRowTransform, result.XColTransform);

            //var X_fromY = ReconstructImage(projX, result.YRowTransform, result.YColTransform);
            //var Y_fromX = ReconstructImage(Y[selectedIndex], result.XRowTransform, result.XColTransform);

            //var X_fromY = ReconstructXFromY(Y[selectedIndex], result.XRowTransform, result.XColTransform, result.YRowTransform, result.YColTransform);
            //var Y_fromX = ReconstructYFromX(X[selectedIndex], result.YRowTransform, result.YColTransform, result.XRowTransform, result.XColTransform);

            var projX = result.XProjections[selectedIndex];
            var projY = result.YProjections[selectedIndex];


            //double X_fromYcorr = MatrixHelper.Correlation(Flatten(X_fromY), Flatten(X[selectedIndex]));
            //double Y_fromXcorr = MatrixHelper.Correlation(Flatten(Y_fromX), Flatten(Y[selectedIndex]));


            double projCorr = MatrixHelper.Correlation(Flatten(projX), Flatten(projY));

            if (isCascade)
            {
                picOrigPhotoCascade.Image = origPhoto;
                picOrigSketchCascade.Image = origSketch;
                picRecPhotoCascade.Image = MatrixToBitmap(X_approx);
                picRecSketchCascade.Image = MatrixToBitmap(Y_approx);
                //picPhotosFromSketchCascade.Image = MatrixToBitmap(X_fromY);
                //picSketchFromPhotosCascade.Image= MatrixToBitmap(Y_fromX);
                lblCorrOriginalCascade.Text = $"Корреляция исходных: {origCorr:F4}";
                lblCorrProjCascade.Text = $"Корреляция проекций: {projCorr:F4}";
                //CorrPhotoFromSketchCascade.Text = $"Корреляция исходного и Xfrom_Y: {X_fromYcorr:F4}";
                //CorrSketchFromPhotoCascade.Text = $"Корреляция исходного и Yfrom_X: {Y_fromXcorr:F4}";
            }
            else
            {
                picOrigPhotoParallel.Image = origPhoto;
                picOrigSketchParallel.Image = origSketch;
                picRecPhotoParallel.Image = MatrixToBitmap(X_approx);
                picRecSketchParallel.Image = MatrixToBitmap(Y_approx);
                //picCorrXfromYParallel.Image = MatrixToBitmap(X_fromY);
                //picCorrYfromXParallel.Image = MatrixToBitmap(Y_fromX);
                lblCorrOriginalParallel.Text = $"Корреляция исходных: {origCorr:F4}";
                lblCorrProjParallel.Text = $"Корреляция проекций: {projCorr:F4}";
                //lblCorrXFromYParallel.Text = $"Корреляция исходного и Xfrom_Y: {X_fromYcorr:F4}";
                //lblCorrYFromXParallel.Text = $"Корреляция исходного и Yfrom_X: {Y_fromXcorr:F4}";

            }
        }

        private List<List<double>> ReconstructImage(List<List<double>> original, List<List<double>> A, List<List<double>> B)
        {
            var A_mat = original.ToMathNetMatrix();
            var A_mat_ = A.ToMathNetMatrix();
            var B_mat_ = B.ToMathNetMatrix();

            var P = A_mat_.Transpose() * A_mat * B_mat_;
            var recon = A_mat_ * P * B_mat_.Transpose();
            return recon.ToListMatrix();
        }

        private void DrawEigenvaluesAndVectors(bool isCascade)
        {
            var result = isCascade ? cascadeResult : parallelResult;
            if (result == null) return;

            var chartEigen = isCascade ? chartEigenvaluesCascade : chartEigenvaluesParallel;
            var chartEigenvec = isCascade ? chartEigenvectorsCascade : chartEigenvectorsParallel;

            // Настройка осей и легенды
            SetupChart(chartEigen, "Номер компоненты", "Собственное значение", false);
            SetupChart(chartEigenvec, "Индекс", "Значение", true);

            // Собственные значения
            chartEigen.Series[0].Points.Clear();
            for (int i = 0; i < result.XRowEigenvalues.Count; i++)
                chartEigen.Series[0].Points.AddXY(i + 1, result.XRowEigenvalues[i]);

            // Собственные векторы (первые 3)
            chartEigenvec.Series.Clear();
            if (result.XRowEigenvectors != null && result.XRowEigenvectors.Count > 0)
            {
                int numToShow = Math.Min(3, result.XRowEigenvectors.Count);
                for (int k = 0; k < numToShow; k++)
                {
                    var series = new Series($"Вектор {k + 1}") { ChartType = SeriesChartType.Line };
                    var vec = result.XRowEigenvectors[k];
                    for (int i = 0; i < vec.Count; i++)
                        series.Points.AddXY(i, vec[i][0]);
                    chartEigenvec.Series.Add(series);
                }
            }
        }

        private void ShowProjection(bool isCascade)
        {
            var result = isCascade ? cascadeResult : parallelResult;
            if (result == null || selectedIndex >= result.XProjections.Count) return;

            var projX = result.XProjections[selectedIndex];
            var projY = result.YProjections[selectedIndex];

            // Преобразуем матрицы проекций в одномерный вектор (плоское представление)
            var vectorX = new List<double>();
            foreach (var row in projX)
                vectorX.AddRange(row);
            var vectorY = new List<double>();
            foreach (var row in projY)
                vectorY.AddRange(row);

            var chart = isCascade ? chartProjectionCascade : chartProjectionParallel;

            // Настройка осей и легенды
            SetupChart(chart, "Индекс", "Значение", true);

            chart.Series.Clear();

            // Серия для проекции X
            var seriesX = new Series("Проекция X") { ChartType = SeriesChartType.Line };
            for (int i = 0; i < vectorX.Count; i++)
                seriesX.Points.AddXY(i, vectorX[i]);
            chart.Series.Add(seriesX);

            // Серия для проекции Y
            var seriesY = new Series("Проекция Y") { ChartType = SeriesChartType.Line };
            for (int i = 0; i < vectorY.Count; i++)
                seriesY.Points.AddXY(i, vectorY[i]);
            chart.Series.Add(seriesY);
        }


        // Обработчики для каскадной вкладки
        private void BtnPrevCascade_Click(object sender, EventArgs e) => Navigate(-1, true);
        private void BtnNextCascade_Click(object sender, EventArgs e) => Navigate(1, true);
        private void CmbPairCascade_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPairCascade.SelectedIndex >= 0)
                selectedIndex = cmbPairCascade.SelectedIndex;
            UpdateDisplay(true);
            ShowProjection(true); // обновляем график проекции
        }

        private void BtnShowProjCascade_Click(object sender, EventArgs e) => ShowProjection(true);

        // Обработчики для параллельной вкладки
        private void BtnPrevParallel_Click(object sender, EventArgs e) => Navigate(-1, false);
        private void BtnNextParallel_Click(object sender, EventArgs e) => Navigate(1, false);
        private void CmbPairParallel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPairCascade.SelectedIndex >= 0)
                selectedIndex = cmbPairCascade.SelectedIndex;
            UpdateDisplay(true);
            ShowProjection(true); // обновляем график проекции
        }

        private void BtnShowProjParallel_Click(object sender, EventArgs e) => ShowProjection(false);

        private List<double> Flatten(List<List<double>> matrix)
        {
            return matrix.SelectMany(row => row).ToList();
        }

        private void btnLoadImgPhotosPLS_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Выберите папку, содержащую подпапки photos и sketches";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LoadDataPhotosForPLS(fbd.SelectedPath);
                }
            }
        }

        private void btnLoadImgDogsCCA_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Выберите папку, содержащую подпапки photos и sketches";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LoadImagesFromFolderDogsForCCA(fbd.SelectedPath);
                }
            }
        }
    }
}