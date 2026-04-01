using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MathNet.Numerics.LinearAlgebra;

namespace _2DCCAPLSR_ver2._0
{
    public class TwoDimensionalCCAResult //класс для хранения результатов работы 2DССА
    {
        public List<List<List<double>>> XProjections { get; set; }
        public List<List<List<double>>> YProjections { get; set; }

        public List<List<double>> MeanX { get; set; }
        public List<List<double>> MeanY { get; set; }
        public List<List<double>> XRowTransform { get; set; }
        public List<List<double>> XColTransform { get; set; }
        public List<List<double>> YRowTransform { get; set; }
        public List<List<double>> YColTransform { get; set; }

        public List<double> XRowEigenvalues { get; set; }
        public List<List<List<double>>> XRowEigenvectors { get; set; }
        public List<double> XColEigenvalues { get; set; }
        public List<List<List<double>>> XColEigenvectors { get; set; }

        public List<double> YRowEigenvalues { get; set; }
        public List<List<List<double>>> YRowEigenvectors { get; set; }
        public List<double> YColEigenvalues { get; set; }
        public List<List<List<double>>> YColEigenvectors { get; set; }
    }

    public class TwoDimensionalCCA
    {
        public TwoDimensionalCCAResult Fit( //основной метод, применяющий 2DCCA к двум спискам изображений в виде матриц
            List<List<List<double>>> X,
            List<List<List<double>>> Y,
            int numComponentsRows = -1,
            int numComponentsCols = -1)
        {
            if (X.Count != Y.Count)
                throw new ArgumentException("Число изображений в X и Y должно совпадать.");

            int n = X.Count; //всего изображений
            int rows = X[0].Count; // столбцы
            int cols = X[0][0].Count;//строки

            var meanX = TwoDimensionalCCAHelper.ComputeMeanMatrix(X); //средняя матрица X
            var meanY = TwoDimensionalCCAHelper.ComputeMeanMatrix(Y);//средняя матрица Y

            var XCentered = TwoDimensionalCCAHelper.CenterMatrices(X, meanX); //нормализуем матрицы
            var YCentered = TwoDimensionalCCAHelper.CenterMatrices(Y, meanY);
            //матрицы преобразований столбцов
            var (CxxRow, CyyRow, CxyRow) = TwoDimensionalCCAHelper.ComputeRowCovariances(XCentered, YCentered, n); //находим матрицы ковариации для столбцов
            var (U, W, eigenvalsRow, eigenvecsRow) = TwoDimensionalCCAHelper.SolveGeneralizedEigenProblem(CxxRow, CyyRow, CxyRow, numComponentsRows); //решаем Rx =  Cxx^-1 * Cxy * Cyy^-1 * Cyx
                                                                                                                                                      // для Ry находим домножением матрицы собственных векторов на Cyx и Cyy^-1
            var XCenteredT = TwoDimensionalCCAHelper.TransposeMatrices(XCentered);// транспонируем матрицы, для работы со строками
            var YCenteredT = TwoDimensionalCCAHelper.TransposeMatrices(YCentered);
            var (CxxCol, CyyCol, CxyCol) = TwoDimensionalCCAHelper.ComputeRowCovariances(XCenteredT, YCenteredT, n); // матрицы ковариаций для строк
            //матрицы преобразований строк
            var (V, Z, eigenvalsCol, eigenvecsCol) = TwoDimensionalCCAHelper.SolveGeneralizedEigenProblem(CxxCol, CyyCol, CxyCol, numComponentsCols);

            var XProjections = TwoDimensionalCCAHelper.ComputeProjections(XCentered, U, V); //проецируем в пространство CCA 
            var YProjections = TwoDimensionalCCAHelper.ComputeProjections(YCentered, W, Z);

            return new TwoDimensionalCCAResult
            {
                XProjections = XProjections,
                YProjections = YProjections,
                XRowTransform = U.ToListMatrix(),
                XColTransform = V.ToListMatrix(),
                YRowTransform = W.ToListMatrix(),
                YColTransform = Z.ToListMatrix(),
                MeanX = meanX,
                MeanY = meanY,
                XRowEigenvalues = eigenvalsRow,
                XRowEigenvectors = eigenvecsRow.Select(m => m.ToListMatrix()).ToList(),
                XColEigenvalues = eigenvalsCol,
                XColEigenvectors = eigenvecsCol.Select(m => m.ToListMatrix()).ToList(),
                YRowEigenvalues = eigenvalsRow,
                YRowEigenvectors = eigenvecsRow.Select(m => m.ToListMatrix()).ToList(),
                YColEigenvalues = eigenvalsCol,
                YColEigenvectors = eigenvecsCol.Select(m => m.ToListMatrix()).ToList()
            };
        }
    }

    public class ParallelTwoDimensionalCCA
    {
        public TwoDimensionalCCAResult Fit(
            List<List<List<double>>> X,
            List<List<List<double>>> Y,
            int numComponentsRows = -1,
            int numComponentsCols = -1)
        {
            if (X.Count != Y.Count)
                throw new ArgumentException("Число изображений в X и Y должно совпадать.");

            int n = X.Count;
            int rows = X[0].Count;
            int cols = X[0][0].Count;

            var meanX = TwoDimensionalCCAHelper.ComputeMeanMatrix(X);
            var meanY = TwoDimensionalCCAHelper.ComputeMeanMatrix(Y);

            var XCentered = TwoDimensionalCCAHelper.CenterMatrices(X, meanX);
            var YCentered = TwoDimensionalCCAHelper.CenterMatrices(Y, meanY);

            var rowTask = Task.Run(() =>
            {
                var (CxxRow, CyyRow, CxyRow) = TwoDimensionalCCAHelper.ComputeRowCovariances(XCentered, YCentered, n);
                var (U, W, eigenvalsRow, eigenvecsRow) = TwoDimensionalCCAHelper.SolveGeneralizedEigenProblem(CxxRow, CyyRow, CxyRow, numComponentsRows);
                return (U, W, eigenvalsRow, eigenvecsRow);
            });

            var colTask = Task.Run(() =>
            {
                var XCenteredT = TwoDimensionalCCAHelper.TransposeMatrices(XCentered);
                var YCenteredT = TwoDimensionalCCAHelper.TransposeMatrices(YCentered);
                var (CxxCol, CyyCol, CxyCol) = TwoDimensionalCCAHelper.ComputeRowCovariances(XCenteredT, YCenteredT, n);
                var (V, Z, eigenvalsCol, eigenvecsCol) = TwoDimensionalCCAHelper.SolveGeneralizedEigenProblem(CxxCol, CyyCol, CxyCol, numComponentsCols);
                return (V, Z, eigenvalsCol, eigenvecsCol);
            });

            Task.WaitAll(rowTask, colTask);

            var rowResult = rowTask.Result;
            var colResult = colTask.Result;

            var XProjections = TwoDimensionalCCAHelper.ComputeProjections(XCentered, rowResult.U, colResult.V);
            var YProjections = TwoDimensionalCCAHelper.ComputeProjections(YCentered, rowResult.W, colResult.Z);

            return new TwoDimensionalCCAResult
            {
                XProjections = XProjections,
                YProjections = YProjections,
                XRowTransform = rowResult.U.ToListMatrix(),
                XColTransform = colResult.V.ToListMatrix(),
                YRowTransform = rowResult.W.ToListMatrix(),
                YColTransform = colResult.Z.ToListMatrix(),
                MeanX = meanX,
                MeanY = meanY,
                XRowEigenvalues = rowResult.eigenvalsRow,
                XRowEigenvectors = rowResult.eigenvecsRow.Select(m => m.ToListMatrix()).ToList(),
                XColEigenvalues = colResult.eigenvalsCol,
                XColEigenvectors = colResult.eigenvecsCol.Select(m => m.ToListMatrix()).ToList(),
                YRowEigenvalues = rowResult.eigenvalsRow,
                YRowEigenvectors = rowResult.eigenvecsRow.Select(m => m.ToListMatrix()).ToList(),
                YColEigenvalues = colResult.eigenvalsCol,
                YColEigenvectors = colResult.eigenvecsCol.Select(m => m.ToListMatrix()).ToList()
            };
        }
    }
}