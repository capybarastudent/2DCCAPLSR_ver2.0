namespace _2DCCAPLSR_ver2._0
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Общие элементы
        private System.Windows.Forms.Button btnLoadImages;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.NumericUpDown numComponents;
        private System.Windows.Forms.Label lblComponents;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabCascade;
        private System.Windows.Forms.TabPage tabParallel;
        private System.Windows.Forms.TabPage tabPLS; // новая вкладка

        // Элементы каскадной вкладки
        private System.Windows.Forms.PictureBox picOrigPhotoCascade;
        private System.Windows.Forms.PictureBox picOrigSketchCascade;
        private System.Windows.Forms.PictureBox picRecPhotoCascade;
        private System.Windows.Forms.PictureBox picRecSketchCascade;
        private System.Windows.Forms.Button btnPrevCascade;
        private System.Windows.Forms.Button btnNextCascade;
        private System.Windows.Forms.ComboBox cmbPairCascade;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEigenvaluesCascade;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEigenvectorsCascade;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProjectionCascade;
        private System.Windows.Forms.Button btnShowProjCascade;

        // Элементы параллельной вкладки
        private System.Windows.Forms.PictureBox picOrigPhotoParallel;
        private System.Windows.Forms.PictureBox picOrigSketchParallel;
        private System.Windows.Forms.PictureBox picRecPhotoParallel;
        private System.Windows.Forms.PictureBox picRecSketchParallel;
        private System.Windows.Forms.Button btnPrevParallel;
        private System.Windows.Forms.Button btnNextParallel;
        private System.Windows.Forms.ComboBox cmbPairParallel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEigenvaluesParallel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEigenvectorsParallel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProjectionParallel;
        private System.Windows.Forms.Button btnShowProjParallel;

        // Элементы вкладки PLS (люди и собаки)
        private System.Windows.Forms.Button btnLoadDataPLS;
        private System.Windows.Forms.Button btnRunPLS;
        private System.Windows.Forms.NumericUpDown numComponentsPLS;
        private System.Windows.Forms.Label lblComponentsPLS;
        private System.Windows.Forms.ComboBox cmbPairPLS;
        private System.Windows.Forms.Button btnPrevPLS;
        private System.Windows.Forms.Button btnNextPLS;
        private System.Windows.Forms.PictureBox picOrigHumans;
        private System.Windows.Forms.PictureBox picOrigDogs;
        private System.Windows.Forms.PictureBox picRecHumans;
        private System.Windows.Forms.PictureBox picRecDogs;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEigenvaluesPLS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEigenvectorsPLS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProjectionPLS;
        private System.Windows.Forms.Button btnShowProjPLS;
        private System.Windows.Forms.Label lblCorrOriginalPLS;
        private System.Windows.Forms.Label lblCorrProjPLS;

        // Вспомогательные панели
        private System.Windows.Forms.FlowLayoutPanel panelControls;
        private System.Windows.Forms.TableLayoutPanel mainPanelCascade;
        private System.Windows.Forms.FlowLayoutPanel navPanelCascade;
        private System.Windows.Forms.TableLayoutPanel imgPanelCascade;
        private System.Windows.Forms.TableLayoutPanel chartPanelCascade;
        private System.Windows.Forms.TableLayoutPanel projPanelCascade;
        private System.Windows.Forms.TableLayoutPanel mainPanelParallel;
        private System.Windows.Forms.FlowLayoutPanel navPanelParallel;
        private System.Windows.Forms.TableLayoutPanel imgPanelParallel;
        private System.Windows.Forms.TableLayoutPanel chartPanelParallel;
        private System.Windows.Forms.TableLayoutPanel projPanelParallel;
        private System.Windows.Forms.TableLayoutPanel mainPanelPLS;
        private System.Windows.Forms.FlowLayoutPanel navPanelPLS;
        private System.Windows.Forms.TableLayoutPanel imgPanelPLS;
        private System.Windows.Forms.TableLayoutPanel chartPanelPLS;
        private System.Windows.Forms.TableLayoutPanel projPanelPLS;

        private System.Windows.Forms.Label lblCorrOriginalCascade;
        private System.Windows.Forms.Label lblCorrProjCascade;
        private System.Windows.Forms.Label lblCorrOriginalParallel;
        private System.Windows.Forms.Label lblCorrProjParallel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea9 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnLoadImages = new System.Windows.Forms.Button();
            this.btnRun = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoadImgDogsCCA = new System.Windows.Forms.Button();
            this.lblComponents = new System.Windows.Forms.Label();
            this.numComponents = new System.Windows.Forms.NumericUpDown();
            this.btnLoadDataPLS = new System.Windows.Forms.Button();
            this.btnLoadImgPhotosPLS = new System.Windows.Forms.Button();
            this.lblComponentsPLS = new System.Windows.Forms.Label();
            this.numComponentsPLS = new System.Windows.Forms.NumericUpDown();
            this.btnRunPLS = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabCascade = new System.Windows.Forms.TabPage();
            this.mainPanelCascade = new System.Windows.Forms.TableLayoutPanel();
            this.navPanelCascade = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrevCascade = new System.Windows.Forms.Button();
            this.btnNextCascade = new System.Windows.Forms.Button();
            this.cmbPairCascade = new System.Windows.Forms.ComboBox();
            this.imgPanelCascade = new System.Windows.Forms.TableLayoutPanel();
            this.picOrigPhotoCascade = new System.Windows.Forms.PictureBox();
            this.picOrigSketchCascade = new System.Windows.Forms.PictureBox();
            this.picRecPhotoCascade = new System.Windows.Forms.PictureBox();
            this.picRecSketchCascade = new System.Windows.Forms.PictureBox();
            this.lblCorrOriginalCascade = new System.Windows.Forms.Label();
            this.lblCorrProjCascade = new System.Windows.Forms.Label();
            this.chartPanelCascade = new System.Windows.Forms.TableLayoutPanel();
            this.chartEigenvaluesCascade = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartEigenvectorsCascade = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.projPanelCascade = new System.Windows.Forms.TableLayoutPanel();
            this.chartProjectionCascade = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnShowProjCascade = new System.Windows.Forms.Button();
            this.tabParallel = new System.Windows.Forms.TabPage();
            this.mainPanelParallel = new System.Windows.Forms.TableLayoutPanel();
            this.navPanelParallel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrevParallel = new System.Windows.Forms.Button();
            this.btnNextParallel = new System.Windows.Forms.Button();
            this.cmbPairParallel = new System.Windows.Forms.ComboBox();
            this.imgPanelParallel = new System.Windows.Forms.TableLayoutPanel();
            this.picOrigPhotoParallel = new System.Windows.Forms.PictureBox();
            this.picOrigSketchParallel = new System.Windows.Forms.PictureBox();
            this.picRecPhotoParallel = new System.Windows.Forms.PictureBox();
            this.picRecSketchParallel = new System.Windows.Forms.PictureBox();
            this.lblCorrOriginalParallel = new System.Windows.Forms.Label();
            this.lblCorrProjParallel = new System.Windows.Forms.Label();
            this.picCorrXfromYParallel = new System.Windows.Forms.PictureBox();
            this.picCorrYfromXParallel = new System.Windows.Forms.PictureBox();
            this.lblCorrXFromYParallel = new System.Windows.Forms.Label();
            this.lblCorrYFromXParallel = new System.Windows.Forms.Label();
            this.chartPanelParallel = new System.Windows.Forms.TableLayoutPanel();
            this.chartEigenvaluesParallel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartEigenvectorsParallel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.projPanelParallel = new System.Windows.Forms.TableLayoutPanel();
            this.chartProjectionParallel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnShowProjParallel = new System.Windows.Forms.Button();
            this.tabPLS = new System.Windows.Forms.TabPage();
            this.mainPanelPLS = new System.Windows.Forms.TableLayoutPanel();
            this.navPanelPLS = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrevPLS = new System.Windows.Forms.Button();
            this.btnNextPLS = new System.Windows.Forms.Button();
            this.cmbPairPLS = new System.Windows.Forms.ComboBox();
            this.imgPanelPLS = new System.Windows.Forms.TableLayoutPanel();
            this.picOrigHumans = new System.Windows.Forms.PictureBox();
            this.picOrigDogs = new System.Windows.Forms.PictureBox();
            this.picRecHumans = new System.Windows.Forms.PictureBox();
            this.picRecDogs = new System.Windows.Forms.PictureBox();
            this.lblCorrOriginalPLS = new System.Windows.Forms.Label();
            this.lblCorrProjPLS = new System.Windows.Forms.Label();
            this.picRecDogFromHuman = new System.Windows.Forms.PictureBox();
            this.lblCorrHumanFromDog = new System.Windows.Forms.Label();
            this.lblCorrDogFromHuman = new System.Windows.Forms.Label();
            this.picRecHumanFromDog = new System.Windows.Forms.PictureBox();
            this.chartPanelPLS = new System.Windows.Forms.TableLayoutPanel();
            this.chartEigenvaluesPLS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartEigenvectorsPLS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.projPanelPLS = new System.Windows.Forms.TableLayoutPanel();
            this.chartProjectionPLS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnShowProjPLS = new System.Windows.Forms.Button();
            this.panelControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numComponents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numComponentsPLS)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabCascade.SuspendLayout();
            this.mainPanelCascade.SuspendLayout();
            this.navPanelCascade.SuspendLayout();
            this.imgPanelCascade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigPhotoCascade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigSketchCascade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecPhotoCascade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecSketchCascade)).BeginInit();
            this.chartPanelCascade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvaluesCascade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvectorsCascade)).BeginInit();
            this.projPanelCascade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartProjectionCascade)).BeginInit();
            this.tabParallel.SuspendLayout();
            this.mainPanelParallel.SuspendLayout();
            this.navPanelParallel.SuspendLayout();
            this.imgPanelParallel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigPhotoParallel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigSketchParallel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecPhotoParallel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecSketchParallel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCorrXfromYParallel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCorrYfromXParallel)).BeginInit();
            this.chartPanelParallel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvaluesParallel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvectorsParallel)).BeginInit();
            this.projPanelParallel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartProjectionParallel)).BeginInit();
            this.tabPLS.SuspendLayout();
            this.mainPanelPLS.SuspendLayout();
            this.navPanelPLS.SuspendLayout();
            this.imgPanelPLS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigHumans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigDogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecHumans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecDogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecDogFromHuman)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecHumanFromDog)).BeginInit();
            this.chartPanelPLS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvaluesPLS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvectorsPLS)).BeginInit();
            this.projPanelPLS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartProjectionPLS)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadImages
            // 
            this.btnLoadImages.Location = new System.Drawing.Point(128, 13);
            this.btnLoadImages.Name = "btnLoadImages";
            this.btnLoadImages.Size = new System.Drawing.Size(150, 34);
            this.btnLoadImages.TabIndex = 0;
            this.btnLoadImages.Text = "Загрузить CCA (photos/sketches)";
            this.btnLoadImages.Click += new System.EventHandler(this.BtnLoadImages_Click);
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(456, 13);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(100, 23);
            this.btnRun.TabIndex = 5;
            this.btnRun.Text = "Выполнить CCA";
            this.btnRun.Click += new System.EventHandler(this.BtnRun_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(562, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(146, 13);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Статус: ожидание загрузки";
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.btnLoadImgDogsCCA);
            this.panelControls.Controls.Add(this.btnLoadImages);
            this.panelControls.Controls.Add(this.lblComponents);
            this.panelControls.Controls.Add(this.numComponents);
            this.panelControls.Controls.Add(this.btnRun);
            this.panelControls.Controls.Add(this.lblStatus);
            this.panelControls.Controls.Add(this.btnLoadDataPLS);
            this.panelControls.Controls.Add(this.btnLoadImgPhotosPLS);
            this.panelControls.Controls.Add(this.lblComponentsPLS);
            this.panelControls.Controls.Add(this.numComponentsPLS);
            this.panelControls.Controls.Add(this.btnRunPLS);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControls.Location = new System.Drawing.Point(0, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Padding = new System.Windows.Forms.Padding(10);
            this.panelControls.Size = new System.Drawing.Size(1400, 80);
            this.panelControls.TabIndex = 1;
            // 
            // btnLoadImgDogsCCA
            // 
            this.btnLoadImgDogsCCA.Location = new System.Drawing.Point(13, 13);
            this.btnLoadImgDogsCCA.Name = "btnLoadImgDogsCCA";
            this.btnLoadImgDogsCCA.Size = new System.Drawing.Size(109, 34);
            this.btnLoadImgDogsCCA.TabIndex = 11;
            this.btnLoadImgDogsCCA.Text = "Загрузить CCA (humans/dogs)";
            this.btnLoadImgDogsCCA.UseVisualStyleBackColor = true;
            this.btnLoadImgDogsCCA.Click += new System.EventHandler(this.btnLoadImgDogsCCA_Click);
            // 
            // lblComponents
            // 
            this.lblComponents.AutoSize = true;
            this.lblComponents.Location = new System.Drawing.Point(284, 10);
            this.lblComponents.Name = "lblComponents";
            this.lblComponents.Size = new System.Drawing.Size(100, 13);
            this.lblComponents.TabIndex = 1;
            this.lblComponents.Text = "Число компонент:";
            // 
            // numComponents
            // 
            this.numComponents.Location = new System.Drawing.Point(390, 13);
            this.numComponents.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numComponents.Name = "numComponents";
            this.numComponents.Size = new System.Drawing.Size(60, 20);
            this.numComponents.TabIndex = 2;
            this.numComponents.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnLoadDataPLS
            // 
            this.btnLoadDataPLS.Location = new System.Drawing.Point(714, 13);
            this.btnLoadDataPLS.Name = "btnLoadDataPLS";
            this.btnLoadDataPLS.Size = new System.Drawing.Size(150, 34);
            this.btnLoadDataPLS.TabIndex = 7;
            this.btnLoadDataPLS.Text = "Загрузить PLS (humans/dogs)";
            this.btnLoadDataPLS.Click += new System.EventHandler(this.BtnLoadDataPLS_Click);
            // 
            // btnLoadImgPhotosPLS
            // 
            this.btnLoadImgPhotosPLS.Location = new System.Drawing.Point(870, 13);
            this.btnLoadImgPhotosPLS.Name = "btnLoadImgPhotosPLS";
            this.btnLoadImgPhotosPLS.Size = new System.Drawing.Size(150, 34);
            this.btnLoadImgPhotosPLS.TabIndex = 12;
            this.btnLoadImgPhotosPLS.Text = "Загрузить PLS (photos/sketches)";
            this.btnLoadImgPhotosPLS.Click += new System.EventHandler(this.btnLoadImgPhotosPLS_Click);
            // 
            // lblComponentsPLS
            // 
            this.lblComponentsPLS.AutoSize = true;
            this.lblComponentsPLS.Location = new System.Drawing.Point(1026, 10);
            this.lblComponentsPLS.Name = "lblComponentsPLS";
            this.lblComponentsPLS.Size = new System.Drawing.Size(100, 13);
            this.lblComponentsPLS.TabIndex = 8;
            this.lblComponentsPLS.Text = "Число компонент:";
            // 
            // numComponentsPLS
            // 
            this.numComponentsPLS.Location = new System.Drawing.Point(1132, 13);
            this.numComponentsPLS.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numComponentsPLS.Name = "numComponentsPLS";
            this.numComponentsPLS.Size = new System.Drawing.Size(60, 20);
            this.numComponentsPLS.TabIndex = 9;
            this.numComponentsPLS.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRunPLS
            // 
            this.btnRunPLS.Location = new System.Drawing.Point(1198, 13);
            this.btnRunPLS.Name = "btnRunPLS";
            this.btnRunPLS.Size = new System.Drawing.Size(100, 23);
            this.btnRunPLS.TabIndex = 10;
            this.btnRunPLS.Text = "Выполнить PLS";
            this.btnRunPLS.Click += new System.EventHandler(this.BtnRunPLS_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabCascade);
            this.tabControl.Controls.Add(this.tabParallel);
            this.tabControl.Controls.Add(this.tabPLS);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 80);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1400, 820);
            this.tabControl.TabIndex = 0;
            // 
            // tabCascade
            // 
            this.tabCascade.Controls.Add(this.mainPanelCascade);
            this.tabCascade.Location = new System.Drawing.Point(4, 22);
            this.tabCascade.Name = "tabCascade";
            this.tabCascade.Size = new System.Drawing.Size(1392, 794);
            this.tabCascade.TabIndex = 0;
            this.tabCascade.Text = "Каскадный 2DCCA";
            // 
            // mainPanelCascade
            // 
            this.mainPanelCascade.ColumnCount = 2;
            this.mainPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanelCascade.Controls.Add(this.navPanelCascade, 0, 0);
            this.mainPanelCascade.Controls.Add(this.imgPanelCascade, 0, 1);
            this.mainPanelCascade.Controls.Add(this.chartPanelCascade, 0, 2);
            this.mainPanelCascade.Controls.Add(this.projPanelCascade, 0, 3);
            this.mainPanelCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanelCascade.Location = new System.Drawing.Point(0, 0);
            this.mainPanelCascade.Name = "mainPanelCascade";
            this.mainPanelCascade.RowCount = 4;
            this.mainPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.mainPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.mainPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainPanelCascade.Size = new System.Drawing.Size(1392, 794);
            this.mainPanelCascade.TabIndex = 0;
            // 
            // navPanelCascade
            // 
            this.mainPanelCascade.SetColumnSpan(this.navPanelCascade, 2);
            this.navPanelCascade.Controls.Add(this.btnPrevCascade);
            this.navPanelCascade.Controls.Add(this.btnNextCascade);
            this.navPanelCascade.Controls.Add(this.cmbPairCascade);
            this.navPanelCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navPanelCascade.Location = new System.Drawing.Point(3, 3);
            this.navPanelCascade.Name = "navPanelCascade";
            this.navPanelCascade.Size = new System.Drawing.Size(1386, 34);
            this.navPanelCascade.TabIndex = 0;
            // 
            // btnPrevCascade
            // 
            this.btnPrevCascade.Location = new System.Drawing.Point(3, 3);
            this.btnPrevCascade.Name = "btnPrevCascade";
            this.btnPrevCascade.Size = new System.Drawing.Size(100, 23);
            this.btnPrevCascade.TabIndex = 0;
            this.btnPrevCascade.Text = "< Предыдущая";
            this.btnPrevCascade.Click += new System.EventHandler(this.BtnPrevCascade_Click);
            // 
            // btnNextCascade
            // 
            this.btnNextCascade.Location = new System.Drawing.Point(109, 3);
            this.btnNextCascade.Name = "btnNextCascade";
            this.btnNextCascade.Size = new System.Drawing.Size(100, 23);
            this.btnNextCascade.TabIndex = 1;
            this.btnNextCascade.Text = "Следующая >";
            this.btnNextCascade.Click += new System.EventHandler(this.BtnNextCascade_Click);
            // 
            // cmbPairCascade
            // 
            this.cmbPairCascade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPairCascade.Location = new System.Drawing.Point(215, 3);
            this.cmbPairCascade.Name = "cmbPairCascade";
            this.cmbPairCascade.Size = new System.Drawing.Size(150, 21);
            this.cmbPairCascade.TabIndex = 2;
            this.cmbPairCascade.SelectedIndexChanged += new System.EventHandler(this.CmbPairCascade_SelectedIndexChanged);
            // 
            // imgPanelCascade
            // 
            this.imgPanelCascade.ColumnCount = 5;
            this.mainPanelCascade.SetColumnSpan(this.imgPanelCascade, 2);
            this.imgPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.imgPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.imgPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 372F));
            this.imgPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.imgPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.imgPanelCascade.Controls.Add(this.picOrigPhotoCascade, 0, 1);
            this.imgPanelCascade.Controls.Add(this.picOrigSketchCascade, 1, 1);
            this.imgPanelCascade.Controls.Add(this.picRecPhotoCascade, 0, 3);
            this.imgPanelCascade.Controls.Add(this.picRecSketchCascade, 1, 3);
            this.imgPanelCascade.Controls.Add(this.lblCorrOriginalCascade, 2, 1);
            this.imgPanelCascade.Controls.Add(this.lblCorrProjCascade, 2, 3);
            this.imgPanelCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imgPanelCascade.Location = new System.Drawing.Point(3, 43);
            this.imgPanelCascade.Name = "imgPanelCascade";
            this.imgPanelCascade.RowCount = 4;
            this.imgPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.137255F));
            this.imgPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.27451F));
            this.imgPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.137255F));
            this.imgPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.45098F));
            this.imgPanelCascade.Size = new System.Drawing.Size(1386, 295);
            this.imgPanelCascade.TabIndex = 1;
            // 
            // picOrigPhotoCascade
            // 
            this.picOrigPhotoCascade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrigPhotoCascade.Location = new System.Drawing.Point(3, 12);
            this.picOrigPhotoCascade.Name = "picOrigPhotoCascade";
            this.picOrigPhotoCascade.Size = new System.Drawing.Size(229, 130);
            this.picOrigPhotoCascade.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrigPhotoCascade.TabIndex = 1;
            this.picOrigPhotoCascade.TabStop = false;
            // 
            // picOrigSketchCascade
            // 
            this.picOrigSketchCascade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrigSketchCascade.Location = new System.Drawing.Point(446, 12);
            this.picOrigSketchCascade.Name = "picOrigSketchCascade";
            this.picOrigSketchCascade.Size = new System.Drawing.Size(230, 130);
            this.picOrigSketchCascade.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrigSketchCascade.TabIndex = 3;
            this.picOrigSketchCascade.TabStop = false;
            // 
            // picRecPhotoCascade
            // 
            this.picRecPhotoCascade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecPhotoCascade.Location = new System.Drawing.Point(3, 157);
            this.picRecPhotoCascade.Name = "picRecPhotoCascade";
            this.picRecPhotoCascade.Size = new System.Drawing.Size(229, 135);
            this.picRecPhotoCascade.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecPhotoCascade.TabIndex = 5;
            this.picRecPhotoCascade.TabStop = false;
            // 
            // picRecSketchCascade
            // 
            this.picRecSketchCascade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecSketchCascade.Location = new System.Drawing.Point(446, 157);
            this.picRecSketchCascade.Name = "picRecSketchCascade";
            this.picRecSketchCascade.Size = new System.Drawing.Size(244, 135);
            this.picRecSketchCascade.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecSketchCascade.TabIndex = 7;
            this.picRecSketchCascade.TabStop = false;
            // 
            // lblCorrOriginalCascade
            // 
            this.lblCorrOriginalCascade.AutoSize = true;
            this.lblCorrOriginalCascade.Location = new System.Drawing.Point(889, 9);
            this.lblCorrOriginalCascade.Name = "lblCorrOriginalCascade";
            this.lblCorrOriginalCascade.Size = new System.Drawing.Size(88, 13);
            this.lblCorrOriginalCascade.TabIndex = 8;
            this.lblCorrOriginalCascade.Text = "CorrSketchPhoto";
            // 
            // lblCorrProjCascade
            // 
            this.lblCorrProjCascade.AutoSize = true;
            this.lblCorrProjCascade.Location = new System.Drawing.Point(889, 154);
            this.lblCorrProjCascade.Name = "lblCorrProjCascade";
            this.lblCorrProjCascade.Size = new System.Drawing.Size(44, 13);
            this.lblCorrProjCascade.TabIndex = 9;
            this.lblCorrProjCascade.Text = "ProjCorr";
            // 
            // chartPanelCascade
            // 
            this.chartPanelCascade.ColumnCount = 2;
            this.mainPanelCascade.SetColumnSpan(this.chartPanelCascade, 2);
            this.chartPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.chartPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.chartPanelCascade.Controls.Add(this.chartEigenvaluesCascade, 0, 0);
            this.chartPanelCascade.Controls.Add(this.chartEigenvectorsCascade, 1, 0);
            this.chartPanelCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartPanelCascade.Location = new System.Drawing.Point(3, 344);
            this.chartPanelCascade.Name = "chartPanelCascade";
            this.chartPanelCascade.RowCount = 1;
            this.chartPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.chartPanelCascade.Size = new System.Drawing.Size(1386, 220);
            this.chartPanelCascade.TabIndex = 2;
            // 
            // chartEigenvaluesCascade
            // 
            chartArea1.Name = "ChartArea1";
            this.chartEigenvaluesCascade.ChartAreas.Add(chartArea1);
            this.chartEigenvaluesCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEigenvaluesCascade.Location = new System.Drawing.Point(3, 3);
            this.chartEigenvaluesCascade.Name = "chartEigenvaluesCascade";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Собственные значения";
            this.chartEigenvaluesCascade.Series.Add(series1);
            this.chartEigenvaluesCascade.Size = new System.Drawing.Size(687, 214);
            this.chartEigenvaluesCascade.TabIndex = 0;
            // 
            // chartEigenvectorsCascade
            // 
            chartArea2.Name = "ChartArea2";
            this.chartEigenvectorsCascade.ChartAreas.Add(chartArea2);
            this.chartEigenvectorsCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEigenvectorsCascade.Location = new System.Drawing.Point(696, 3);
            this.chartEigenvectorsCascade.Name = "chartEigenvectorsCascade";
            series2.ChartArea = "ChartArea2";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Name = "Собственные векторы (первые 3)";
            this.chartEigenvectorsCascade.Series.Add(series2);
            this.chartEigenvectorsCascade.Size = new System.Drawing.Size(687, 214);
            this.chartEigenvectorsCascade.TabIndex = 1;
            // 
            // projPanelCascade
            // 
            this.projPanelCascade.ColumnCount = 2;
            this.mainPanelCascade.SetColumnSpan(this.projPanelCascade, 2);
            this.projPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.projPanelCascade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.projPanelCascade.Controls.Add(this.chartProjectionCascade, 0, 0);
            this.projPanelCascade.Controls.Add(this.btnShowProjCascade, 1, 0);
            this.projPanelCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.projPanelCascade.Location = new System.Drawing.Point(3, 570);
            this.projPanelCascade.Name = "projPanelCascade";
            this.projPanelCascade.RowCount = 1;
            this.projPanelCascade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.projPanelCascade.Size = new System.Drawing.Size(1386, 221);
            this.projPanelCascade.TabIndex = 3;
            // 
            // chartProjectionCascade
            // 
            chartArea3.Name = "ChartArea3";
            this.chartProjectionCascade.ChartAreas.Add(chartArea3);
            this.chartProjectionCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartProjectionCascade.Location = new System.Drawing.Point(3, 3);
            this.chartProjectionCascade.Name = "chartProjectionCascade";
            series3.ChartArea = "ChartArea3";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Name = "Проекция";
            this.chartProjectionCascade.Series.Add(series3);
            this.chartProjectionCascade.Size = new System.Drawing.Size(1102, 215);
            this.chartProjectionCascade.TabIndex = 0;
            // 
            // btnShowProjCascade
            // 
            this.btnShowProjCascade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShowProjCascade.Location = new System.Drawing.Point(1111, 3);
            this.btnShowProjCascade.Name = "btnShowProjCascade";
            this.btnShowProjCascade.Size = new System.Drawing.Size(272, 215);
            this.btnShowProjCascade.TabIndex = 1;
            this.btnShowProjCascade.Text = "Показать проекцию";
            this.btnShowProjCascade.Click += new System.EventHandler(this.BtnShowProjCascade_Click);
            // 
            // tabParallel
            // 
            this.tabParallel.Controls.Add(this.mainPanelParallel);
            this.tabParallel.Location = new System.Drawing.Point(4, 22);
            this.tabParallel.Name = "tabParallel";
            this.tabParallel.Size = new System.Drawing.Size(1392, 794);
            this.tabParallel.TabIndex = 1;
            this.tabParallel.Text = "Параллельный 2DCCA";
            // 
            // mainPanelParallel
            // 
            this.mainPanelParallel.ColumnCount = 2;
            this.mainPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanelParallel.Controls.Add(this.navPanelParallel, 0, 0);
            this.mainPanelParallel.Controls.Add(this.imgPanelParallel, 0, 1);
            this.mainPanelParallel.Controls.Add(this.chartPanelParallel, 0, 2);
            this.mainPanelParallel.Controls.Add(this.projPanelParallel, 0, 3);
            this.mainPanelParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanelParallel.Location = new System.Drawing.Point(0, 0);
            this.mainPanelParallel.Name = "mainPanelParallel";
            this.mainPanelParallel.RowCount = 4;
            this.mainPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.mainPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.mainPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainPanelParallel.Size = new System.Drawing.Size(1392, 794);
            this.mainPanelParallel.TabIndex = 0;
            // 
            // navPanelParallel
            // 
            this.mainPanelParallel.SetColumnSpan(this.navPanelParallel, 2);
            this.navPanelParallel.Controls.Add(this.btnPrevParallel);
            this.navPanelParallel.Controls.Add(this.btnNextParallel);
            this.navPanelParallel.Controls.Add(this.cmbPairParallel);
            this.navPanelParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navPanelParallel.Location = new System.Drawing.Point(3, 3);
            this.navPanelParallel.Name = "navPanelParallel";
            this.navPanelParallel.Size = new System.Drawing.Size(1386, 34);
            this.navPanelParallel.TabIndex = 0;
            // 
            // btnPrevParallel
            // 
            this.btnPrevParallel.Location = new System.Drawing.Point(3, 3);
            this.btnPrevParallel.Name = "btnPrevParallel";
            this.btnPrevParallel.Size = new System.Drawing.Size(100, 23);
            this.btnPrevParallel.TabIndex = 0;
            this.btnPrevParallel.Text = "< Предыдущая";
            this.btnPrevParallel.Click += new System.EventHandler(this.BtnPrevParallel_Click);
            // 
            // btnNextParallel
            // 
            this.btnNextParallel.Location = new System.Drawing.Point(109, 3);
            this.btnNextParallel.Name = "btnNextParallel";
            this.btnNextParallel.Size = new System.Drawing.Size(100, 23);
            this.btnNextParallel.TabIndex = 1;
            this.btnNextParallel.Text = "Следующая >";
            this.btnNextParallel.Click += new System.EventHandler(this.BtnNextParallel_Click);
            // 
            // cmbPairParallel
            // 
            this.cmbPairParallel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPairParallel.Location = new System.Drawing.Point(215, 3);
            this.cmbPairParallel.Name = "cmbPairParallel";
            this.cmbPairParallel.Size = new System.Drawing.Size(150, 21);
            this.cmbPairParallel.TabIndex = 2;
            this.cmbPairParallel.SelectedIndexChanged += new System.EventHandler(this.CmbPairParallel_SelectedIndexChanged);
            // 
            // imgPanelParallel
            // 
            this.imgPanelParallel.ColumnCount = 5;
            this.mainPanelParallel.SetColumnSpan(this.imgPanelParallel, 2);
            this.imgPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.1254F));
            this.imgPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.8746F));
            this.imgPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 272F));
            this.imgPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 301F));
            this.imgPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.imgPanelParallel.Controls.Add(this.picOrigPhotoParallel, 0, 1);
            this.imgPanelParallel.Controls.Add(this.picOrigSketchParallel, 1, 1);
            this.imgPanelParallel.Controls.Add(this.picRecPhotoParallel, 0, 3);
            this.imgPanelParallel.Controls.Add(this.picRecSketchParallel, 1, 3);
            this.imgPanelParallel.Controls.Add(this.lblCorrOriginalParallel, 2, 1);
            this.imgPanelParallel.Controls.Add(this.lblCorrProjParallel, 2, 3);
            this.imgPanelParallel.Controls.Add(this.picCorrXfromYParallel, 3, 1);
            this.imgPanelParallel.Controls.Add(this.picCorrYfromXParallel, 3, 3);
            this.imgPanelParallel.Controls.Add(this.lblCorrXFromYParallel, 4, 1);
            this.imgPanelParallel.Controls.Add(this.lblCorrYFromXParallel, 4, 3);
            this.imgPanelParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imgPanelParallel.Location = new System.Drawing.Point(3, 43);
            this.imgPanelParallel.Name = "imgPanelParallel";
            this.imgPanelParallel.RowCount = 4;
            this.imgPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.137255F));
            this.imgPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.27451F));
            this.imgPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.529412F));
            this.imgPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.84314F));
            this.imgPanelParallel.Size = new System.Drawing.Size(1386, 295);
            this.imgPanelParallel.TabIndex = 1;
            // 
            // picOrigPhotoParallel
            // 
            this.picOrigPhotoParallel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrigPhotoParallel.Location = new System.Drawing.Point(3, 12);
            this.picOrigPhotoParallel.Name = "picOrigPhotoParallel";
            this.picOrigPhotoParallel.Size = new System.Drawing.Size(206, 111);
            this.picOrigPhotoParallel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrigPhotoParallel.TabIndex = 1;
            this.picOrigPhotoParallel.TabStop = false;
            // 
            // picOrigSketchParallel
            // 
            this.picOrigSketchParallel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrigSketchParallel.Location = new System.Drawing.Point(301, 12);
            this.picOrigSketchParallel.Name = "picOrigSketchParallel";
            this.picOrigSketchParallel.Size = new System.Drawing.Size(184, 111);
            this.picOrigSketchParallel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrigSketchParallel.TabIndex = 3;
            this.picOrigSketchParallel.TabStop = false;
            // 
            // picRecPhotoParallel
            // 
            this.picRecPhotoParallel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecPhotoParallel.Location = new System.Drawing.Point(3, 157);
            this.picRecPhotoParallel.Name = "picRecPhotoParallel";
            this.picRecPhotoParallel.Size = new System.Drawing.Size(206, 117);
            this.picRecPhotoParallel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecPhotoParallel.TabIndex = 5;
            this.picRecPhotoParallel.TabStop = false;
            // 
            // picRecSketchParallel
            // 
            this.picRecSketchParallel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecSketchParallel.Location = new System.Drawing.Point(301, 157);
            this.picRecSketchParallel.Name = "picRecSketchParallel";
            this.picRecSketchParallel.Size = new System.Drawing.Size(184, 117);
            this.picRecSketchParallel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecSketchParallel.TabIndex = 7;
            this.picRecSketchParallel.TabStop = false;
            // 
            // lblCorrOriginalParallel
            // 
            this.lblCorrOriginalParallel.AutoSize = true;
            this.lblCorrOriginalParallel.Location = new System.Drawing.Point(585, 9);
            this.lblCorrOriginalParallel.Name = "lblCorrOriginalParallel";
            this.lblCorrOriginalParallel.Size = new System.Drawing.Size(35, 13);
            this.lblCorrOriginalParallel.TabIndex = 8;
            this.lblCorrOriginalParallel.Text = "label1";
            // 
            // lblCorrProjParallel
            // 
            this.lblCorrProjParallel.AutoSize = true;
            this.lblCorrProjParallel.Location = new System.Drawing.Point(585, 154);
            this.lblCorrProjParallel.Name = "lblCorrProjParallel";
            this.lblCorrProjParallel.Size = new System.Drawing.Size(35, 13);
            this.lblCorrProjParallel.TabIndex = 9;
            this.lblCorrProjParallel.Text = "label1";
            // 
            // picCorrXfromYParallel
            // 
            this.picCorrXfromYParallel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCorrXfromYParallel.Location = new System.Drawing.Point(857, 12);
            this.picCorrXfromYParallel.Name = "picCorrXfromYParallel";
            this.picCorrXfromYParallel.Size = new System.Drawing.Size(206, 129);
            this.picCorrXfromYParallel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCorrXfromYParallel.TabIndex = 10;
            this.picCorrXfromYParallel.TabStop = false;
            // 
            // picCorrYfromXParallel
            // 
            this.picCorrYfromXParallel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCorrYfromXParallel.Location = new System.Drawing.Point(857, 157);
            this.picCorrYfromXParallel.Name = "picCorrYfromXParallel";
            this.picCorrYfromXParallel.Size = new System.Drawing.Size(206, 135);
            this.picCorrYfromXParallel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCorrYfromXParallel.TabIndex = 11;
            this.picCorrYfromXParallel.TabStop = false;
            // 
            // lblCorrXFromYParallel
            // 
            this.lblCorrXFromYParallel.AutoSize = true;
            this.lblCorrXFromYParallel.Location = new System.Drawing.Point(1158, 9);
            this.lblCorrXFromYParallel.Name = "lblCorrXFromYParallel";
            this.lblCorrXFromYParallel.Size = new System.Drawing.Size(35, 13);
            this.lblCorrXFromYParallel.TabIndex = 12;
            this.lblCorrXFromYParallel.Text = "label1";
            // 
            // lblCorrYFromXParallel
            // 
            this.lblCorrYFromXParallel.AutoSize = true;
            this.lblCorrYFromXParallel.Location = new System.Drawing.Point(1158, 154);
            this.lblCorrYFromXParallel.Name = "lblCorrYFromXParallel";
            this.lblCorrYFromXParallel.Size = new System.Drawing.Size(35, 13);
            this.lblCorrYFromXParallel.TabIndex = 13;
            this.lblCorrYFromXParallel.Text = "label2";
            // 
            // chartPanelParallel
            // 
            this.chartPanelParallel.ColumnCount = 2;
            this.mainPanelParallel.SetColumnSpan(this.chartPanelParallel, 2);
            this.chartPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.chartPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.chartPanelParallel.Controls.Add(this.chartEigenvaluesParallel, 0, 0);
            this.chartPanelParallel.Controls.Add(this.chartEigenvectorsParallel, 1, 0);
            this.chartPanelParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartPanelParallel.Location = new System.Drawing.Point(3, 344);
            this.chartPanelParallel.Name = "chartPanelParallel";
            this.chartPanelParallel.RowCount = 1;
            this.chartPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.chartPanelParallel.Size = new System.Drawing.Size(1386, 220);
            this.chartPanelParallel.TabIndex = 2;
            // 
            // chartEigenvaluesParallel
            // 
            chartArea4.Name = "ChartArea4";
            this.chartEigenvaluesParallel.ChartAreas.Add(chartArea4);
            this.chartEigenvaluesParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEigenvaluesParallel.Location = new System.Drawing.Point(3, 3);
            this.chartEigenvaluesParallel.Name = "chartEigenvaluesParallel";
            series4.ChartArea = "ChartArea4";
            series4.Name = "Собственные значения";
            this.chartEigenvaluesParallel.Series.Add(series4);
            this.chartEigenvaluesParallel.Size = new System.Drawing.Size(687, 214);
            this.chartEigenvaluesParallel.TabIndex = 0;
            // 
            // chartEigenvectorsParallel
            // 
            chartArea5.Name = "ChartArea5";
            this.chartEigenvectorsParallel.ChartAreas.Add(chartArea5);
            this.chartEigenvectorsParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEigenvectorsParallel.Location = new System.Drawing.Point(696, 3);
            this.chartEigenvectorsParallel.Name = "chartEigenvectorsParallel";
            series5.ChartArea = "ChartArea5";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.Name = "Собственные векторы (первые 3)";
            this.chartEigenvectorsParallel.Series.Add(series5);
            this.chartEigenvectorsParallel.Size = new System.Drawing.Size(687, 214);
            this.chartEigenvectorsParallel.TabIndex = 1;
            // 
            // projPanelParallel
            // 
            this.projPanelParallel.ColumnCount = 2;
            this.mainPanelParallel.SetColumnSpan(this.projPanelParallel, 2);
            this.projPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.projPanelParallel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.projPanelParallel.Controls.Add(this.chartProjectionParallel, 0, 0);
            this.projPanelParallel.Controls.Add(this.btnShowProjParallel, 1, 0);
            this.projPanelParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.projPanelParallel.Location = new System.Drawing.Point(3, 570);
            this.projPanelParallel.Name = "projPanelParallel";
            this.projPanelParallel.RowCount = 1;
            this.projPanelParallel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.projPanelParallel.Size = new System.Drawing.Size(1386, 221);
            this.projPanelParallel.TabIndex = 3;
            // 
            // chartProjectionParallel
            // 
            chartArea6.Name = "ChartArea6";
            this.chartProjectionParallel.ChartAreas.Add(chartArea6);
            this.chartProjectionParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartProjectionParallel.Location = new System.Drawing.Point(3, 3);
            this.chartProjectionParallel.Name = "chartProjectionParallel";
            series6.ChartArea = "ChartArea6";
            series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series6.Name = "Проекция";
            this.chartProjectionParallel.Series.Add(series6);
            this.chartProjectionParallel.Size = new System.Drawing.Size(1102, 215);
            this.chartProjectionParallel.TabIndex = 0;
            // 
            // btnShowProjParallel
            // 
            this.btnShowProjParallel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShowProjParallel.Location = new System.Drawing.Point(1111, 3);
            this.btnShowProjParallel.Name = "btnShowProjParallel";
            this.btnShowProjParallel.Size = new System.Drawing.Size(272, 215);
            this.btnShowProjParallel.TabIndex = 1;
            this.btnShowProjParallel.Text = "Показать проекцию";
            this.btnShowProjParallel.Click += new System.EventHandler(this.BtnShowProjParallel_Click);
            // 
            // tabPLS
            // 
            this.tabPLS.Controls.Add(this.mainPanelPLS);
            this.tabPLS.Location = new System.Drawing.Point(4, 22);
            this.tabPLS.Name = "tabPLS";
            this.tabPLS.Size = new System.Drawing.Size(1392, 794);
            this.tabPLS.TabIndex = 2;
            this.tabPLS.Text = "2DPLS";
            // 
            // mainPanelPLS
            // 
            this.mainPanelPLS.ColumnCount = 2;
            this.mainPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanelPLS.Controls.Add(this.navPanelPLS, 0, 0);
            this.mainPanelPLS.Controls.Add(this.imgPanelPLS, 0, 1);
            this.mainPanelPLS.Controls.Add(this.chartPanelPLS, 0, 2);
            this.mainPanelPLS.Controls.Add(this.projPanelPLS, 0, 3);
            this.mainPanelPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanelPLS.Location = new System.Drawing.Point(0, 0);
            this.mainPanelPLS.Name = "mainPanelPLS";
            this.mainPanelPLS.RowCount = 4;
            this.mainPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.mainPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.mainPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainPanelPLS.Size = new System.Drawing.Size(1392, 794);
            this.mainPanelPLS.TabIndex = 0;
            // 
            // navPanelPLS
            // 
            this.mainPanelPLS.SetColumnSpan(this.navPanelPLS, 2);
            this.navPanelPLS.Controls.Add(this.btnPrevPLS);
            this.navPanelPLS.Controls.Add(this.btnNextPLS);
            this.navPanelPLS.Controls.Add(this.cmbPairPLS);
            this.navPanelPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navPanelPLS.Location = new System.Drawing.Point(3, 3);
            this.navPanelPLS.Name = "navPanelPLS";
            this.navPanelPLS.Size = new System.Drawing.Size(1386, 34);
            this.navPanelPLS.TabIndex = 0;
            // 
            // btnPrevPLS
            // 
            this.btnPrevPLS.Location = new System.Drawing.Point(3, 3);
            this.btnPrevPLS.Name = "btnPrevPLS";
            this.btnPrevPLS.Size = new System.Drawing.Size(100, 23);
            this.btnPrevPLS.TabIndex = 0;
            this.btnPrevPLS.Text = "< Предыдущая";
            this.btnPrevPLS.Click += new System.EventHandler(this.BtnPrevPLS_Click);
            // 
            // btnNextPLS
            // 
            this.btnNextPLS.Location = new System.Drawing.Point(109, 3);
            this.btnNextPLS.Name = "btnNextPLS";
            this.btnNextPLS.Size = new System.Drawing.Size(100, 23);
            this.btnNextPLS.TabIndex = 1;
            this.btnNextPLS.Text = "Следующая >";
            this.btnNextPLS.Click += new System.EventHandler(this.BtnNextPLS_Click);
            // 
            // cmbPairPLS
            // 
            this.cmbPairPLS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPairPLS.Location = new System.Drawing.Point(215, 3);
            this.cmbPairPLS.Name = "cmbPairPLS";
            this.cmbPairPLS.Size = new System.Drawing.Size(150, 21);
            this.cmbPairPLS.TabIndex = 2;
            this.cmbPairPLS.SelectedIndexChanged += new System.EventHandler(this.CmbPairPLS_SelectedIndexChanged);
            // 
            // imgPanelPLS
            // 
            this.imgPanelPLS.ColumnCount = 5;
            this.mainPanelPLS.SetColumnSpan(this.imgPanelPLS, 2);
            this.imgPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.imgPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.imgPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.imgPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 268F));
            this.imgPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.imgPanelPLS.Controls.Add(this.picOrigHumans, 0, 1);
            this.imgPanelPLS.Controls.Add(this.picOrigDogs, 1, 1);
            this.imgPanelPLS.Controls.Add(this.picRecHumans, 0, 3);
            this.imgPanelPLS.Controls.Add(this.picRecDogs, 1, 3);
            this.imgPanelPLS.Controls.Add(this.lblCorrOriginalPLS, 2, 1);
            this.imgPanelPLS.Controls.Add(this.lblCorrProjPLS, 2, 3);
            this.imgPanelPLS.Controls.Add(this.picRecDogFromHuman, 3, 3);
            this.imgPanelPLS.Controls.Add(this.lblCorrHumanFromDog, 4, 1);
            this.imgPanelPLS.Controls.Add(this.lblCorrDogFromHuman, 4, 3);
            this.imgPanelPLS.Controls.Add(this.picRecHumanFromDog, 3, 1);
            this.imgPanelPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imgPanelPLS.Location = new System.Drawing.Point(3, 43);
            this.imgPanelPLS.Name = "imgPanelPLS";
            this.imgPanelPLS.RowCount = 4;
            this.imgPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.137255F));
            this.imgPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.27451F));
            this.imgPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.137255F));
            this.imgPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.45098F));
            this.imgPanelPLS.Size = new System.Drawing.Size(1386, 295);
            this.imgPanelPLS.TabIndex = 1;
            // 
            // picOrigHumans
            // 
            this.picOrigHumans.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrigHumans.Location = new System.Drawing.Point(3, 12);
            this.picOrigHumans.Name = "picOrigHumans";
            this.picOrigHumans.Size = new System.Drawing.Size(206, 112);
            this.picOrigHumans.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrigHumans.TabIndex = 1;
            this.picOrigHumans.TabStop = false;
            // 
            // picOrigDogs
            // 
            this.picOrigDogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrigDogs.Location = new System.Drawing.Point(354, 12);
            this.picOrigDogs.Name = "picOrigDogs";
            this.picOrigDogs.Size = new System.Drawing.Size(215, 112);
            this.picOrigDogs.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrigDogs.TabIndex = 3;
            this.picOrigDogs.TabStop = false;
            // 
            // picRecHumans
            // 
            this.picRecHumans.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecHumans.Location = new System.Drawing.Point(3, 157);
            this.picRecHumans.Name = "picRecHumans";
            this.picRecHumans.Size = new System.Drawing.Size(206, 115);
            this.picRecHumans.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecHumans.TabIndex = 5;
            this.picRecHumans.TabStop = false;
            // 
            // picRecDogs
            // 
            this.picRecDogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecDogs.Location = new System.Drawing.Point(354, 157);
            this.picRecDogs.Name = "picRecDogs";
            this.picRecDogs.Size = new System.Drawing.Size(215, 115);
            this.picRecDogs.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecDogs.TabIndex = 7;
            this.picRecDogs.TabStop = false;
            // 
            // lblCorrOriginalPLS
            // 
            this.lblCorrOriginalPLS.AutoSize = true;
            this.lblCorrOriginalPLS.Location = new System.Drawing.Point(705, 9);
            this.lblCorrOriginalPLS.Name = "lblCorrOriginalPLS";
            this.lblCorrOriginalPLS.Size = new System.Drawing.Size(35, 13);
            this.lblCorrOriginalPLS.TabIndex = 8;
            this.lblCorrOriginalPLS.Text = "label1";
            // 
            // lblCorrProjPLS
            // 
            this.lblCorrProjPLS.AutoSize = true;
            this.lblCorrProjPLS.Location = new System.Drawing.Point(705, 154);
            this.lblCorrProjPLS.Name = "lblCorrProjPLS";
            this.lblCorrProjPLS.Size = new System.Drawing.Size(35, 13);
            this.lblCorrProjPLS.TabIndex = 9;
            this.lblCorrProjPLS.Text = "label1";
            // 
            // picRecDogFromHuman
            // 
            this.picRecDogFromHuman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecDogFromHuman.Location = new System.Drawing.Point(880, 157);
            this.picRecDogFromHuman.Name = "picRecDogFromHuman";
            this.picRecDogFromHuman.Size = new System.Drawing.Size(198, 135);
            this.picRecDogFromHuman.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecDogFromHuman.TabIndex = 11;
            this.picRecDogFromHuman.TabStop = false;
            // 
            // lblCorrHumanFromDog
            // 
            this.lblCorrHumanFromDog.AutoSize = true;
            this.lblCorrHumanFromDog.Location = new System.Drawing.Point(1148, 9);
            this.lblCorrHumanFromDog.Name = "lblCorrHumanFromDog";
            this.lblCorrHumanFromDog.Size = new System.Drawing.Size(103, 13);
            this.lblCorrHumanFromDog.TabIndex = 12;
            this.lblCorrHumanFromDog.Text = "CorrHumanFromDog";
            // 
            // lblCorrDogFromHuman
            // 
            this.lblCorrDogFromHuman.AutoSize = true;
            this.lblCorrDogFromHuman.Location = new System.Drawing.Point(1148, 154);
            this.lblCorrDogFromHuman.Name = "lblCorrDogFromHuman";
            this.lblCorrDogFromHuman.Size = new System.Drawing.Size(103, 13);
            this.lblCorrDogFromHuman.TabIndex = 13;
            this.lblCorrDogFromHuman.Text = "CorrDogFromHuman";
            // 
            // picRecHumanFromDog
            // 
            this.picRecHumanFromDog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRecHumanFromDog.Location = new System.Drawing.Point(880, 12);
            this.picRecHumanFromDog.Name = "picRecHumanFromDog";
            this.picRecHumanFromDog.Size = new System.Drawing.Size(198, 130);
            this.picRecHumanFromDog.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecHumanFromDog.TabIndex = 10;
            this.picRecHumanFromDog.TabStop = false;
            // 
            // chartPanelPLS
            // 
            this.chartPanelPLS.ColumnCount = 2;
            this.mainPanelPLS.SetColumnSpan(this.chartPanelPLS, 2);
            this.chartPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.chartPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.chartPanelPLS.Controls.Add(this.chartEigenvaluesPLS, 0, 0);
            this.chartPanelPLS.Controls.Add(this.chartEigenvectorsPLS, 1, 0);
            this.chartPanelPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartPanelPLS.Location = new System.Drawing.Point(3, 344);
            this.chartPanelPLS.Name = "chartPanelPLS";
            this.chartPanelPLS.RowCount = 1;
            this.chartPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.chartPanelPLS.Size = new System.Drawing.Size(1386, 220);
            this.chartPanelPLS.TabIndex = 2;
            // 
            // chartEigenvaluesPLS
            // 
            chartArea7.Name = "ChartArea7";
            this.chartEigenvaluesPLS.ChartAreas.Add(chartArea7);
            this.chartEigenvaluesPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEigenvaluesPLS.Location = new System.Drawing.Point(3, 3);
            this.chartEigenvaluesPLS.Name = "chartEigenvaluesPLS";
            series7.ChartArea = "ChartArea7";
            series7.Name = "Собственные значения";
            this.chartEigenvaluesPLS.Series.Add(series7);
            this.chartEigenvaluesPLS.Size = new System.Drawing.Size(687, 214);
            this.chartEigenvaluesPLS.TabIndex = 0;
            // 
            // chartEigenvectorsPLS
            // 
            chartArea8.Name = "ChartArea8";
            this.chartEigenvectorsPLS.ChartAreas.Add(chartArea8);
            this.chartEigenvectorsPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEigenvectorsPLS.Location = new System.Drawing.Point(696, 3);
            this.chartEigenvectorsPLS.Name = "chartEigenvectorsPLS";
            series8.ChartArea = "ChartArea8";
            series8.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series8.Name = "Собственные векторы (первые 3)";
            this.chartEigenvectorsPLS.Series.Add(series8);
            this.chartEigenvectorsPLS.Size = new System.Drawing.Size(687, 214);
            this.chartEigenvectorsPLS.TabIndex = 1;
            // 
            // projPanelPLS
            // 
            this.projPanelPLS.ColumnCount = 2;
            this.mainPanelPLS.SetColumnSpan(this.projPanelPLS, 2);
            this.projPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.projPanelPLS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.projPanelPLS.Controls.Add(this.chartProjectionPLS, 0, 0);
            this.projPanelPLS.Controls.Add(this.btnShowProjPLS, 1, 0);
            this.projPanelPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.projPanelPLS.Location = new System.Drawing.Point(3, 570);
            this.projPanelPLS.Name = "projPanelPLS";
            this.projPanelPLS.RowCount = 1;
            this.projPanelPLS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.projPanelPLS.Size = new System.Drawing.Size(1386, 221);
            this.projPanelPLS.TabIndex = 3;
            // 
            // chartProjectionPLS
            // 
            chartArea9.Name = "ChartArea9";
            this.chartProjectionPLS.ChartAreas.Add(chartArea9);
            this.chartProjectionPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartProjectionPLS.Location = new System.Drawing.Point(3, 3);
            this.chartProjectionPLS.Name = "chartProjectionPLS";
            series9.ChartArea = "ChartArea9";
            series9.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series9.Name = "Проекция";
            this.chartProjectionPLS.Series.Add(series9);
            this.chartProjectionPLS.Size = new System.Drawing.Size(1102, 215);
            this.chartProjectionPLS.TabIndex = 0;
            // 
            // btnShowProjPLS
            // 
            this.btnShowProjPLS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShowProjPLS.Location = new System.Drawing.Point(1111, 3);
            this.btnShowProjPLS.Name = "btnShowProjPLS";
            this.btnShowProjPLS.Size = new System.Drawing.Size(272, 215);
            this.btnShowProjPLS.TabIndex = 1;
            this.btnShowProjPLS.Text = "Показать проекцию";
            this.btnShowProjPLS.Click += new System.EventHandler(this.BtnShowProjPLS_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1400, 900);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelControls);
            this.Name = "Form1";
            this.Text = "2D CCA / PLS - Анализ изображений";
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numComponents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numComponentsPLS)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabCascade.ResumeLayout(false);
            this.mainPanelCascade.ResumeLayout(false);
            this.navPanelCascade.ResumeLayout(false);
            this.imgPanelCascade.ResumeLayout(false);
            this.imgPanelCascade.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigPhotoCascade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigSketchCascade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecPhotoCascade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecSketchCascade)).EndInit();
            this.chartPanelCascade.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvaluesCascade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvectorsCascade)).EndInit();
            this.projPanelCascade.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartProjectionCascade)).EndInit();
            this.tabParallel.ResumeLayout(false);
            this.mainPanelParallel.ResumeLayout(false);
            this.navPanelParallel.ResumeLayout(false);
            this.imgPanelParallel.ResumeLayout(false);
            this.imgPanelParallel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigPhotoParallel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigSketchParallel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecPhotoParallel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecSketchParallel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCorrXfromYParallel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCorrYfromXParallel)).EndInit();
            this.chartPanelParallel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvaluesParallel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvectorsParallel)).EndInit();
            this.projPanelParallel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartProjectionParallel)).EndInit();
            this.tabPLS.ResumeLayout(false);
            this.mainPanelPLS.ResumeLayout(false);
            this.navPanelPLS.ResumeLayout(false);
            this.imgPanelPLS.ResumeLayout(false);
            this.imgPanelPLS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigHumans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrigDogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecHumans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecDogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecDogFromHuman)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRecHumanFromDog)).EndInit();
            this.chartPanelPLS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvaluesPLS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartEigenvectorsPLS)).EndInit();
            this.projPanelPLS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartProjectionPLS)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox picRecHumanFromDog;
        private System.Windows.Forms.PictureBox picRecDogFromHuman;
        private System.Windows.Forms.Label lblCorrHumanFromDog;
        private System.Windows.Forms.Label lblCorrDogFromHuman;
        private System.Windows.Forms.Button btnLoadImgDogsCCA;
        private System.Windows.Forms.Button btnLoadImgPhotosPLS;
        private System.Windows.Forms.PictureBox picCorrXfromYParallel;
        private System.Windows.Forms.PictureBox picCorrYfromXParallel;
        private System.Windows.Forms.Label lblCorrXFromYParallel;
        private System.Windows.Forms.Label lblCorrYFromXParallel;
    }
}