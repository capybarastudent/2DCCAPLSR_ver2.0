using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MathNet.Numerics.LinearAlgebra;

namespace _2DCCAPLSR_ver2._0
{
    public class TwoDimensionalPLS
    {
        public TwoDimensionalPLSResult Fit( //основной метод PLS
            List<List<List<double>>> X,
            List<List<List<double>>> Y,
            int numComponentsRows = -1,
            int numComponentsCols = -1)
        {
            if (X.Count != Y.Count)
                throw new ArgumentException("Число образцов в X и Y должно совпадать.");

            int n = X.Count;
            int rows = X[0].Count;
            int cols = X[0][0].Count;

            var meanX = TwoDimensionalCCAHelper.ComputeMeanMatrix(X); //средние матрицы для списков изображений 
            var meanY = TwoDimensionalCCAHelper.ComputeMeanMatrix(Y);

            var XCentered = TwoDimensionalCCAHelper.CenterMatrices(X, meanX); //центрируем
            var YCentered = TwoDimensionalCCAHelper.CenterMatrices(Y, meanY);

            // задача по столбцам
            var (CxxRow, CyyRow, CxyRow) = TwoDimensionalCCAHelper.ComputeRowCovariances(XCentered, YCentered, n); //находим матрицу ковариции Cxy для столбцов
            var (U, W, eigenvalsRow, eigenvecsRow) = TwoDimensionalPLSHelper.SolvePLSRowProblem( CxyRow, numComponentsRows); //применяем NIPALS для нахождения собств значений и векторов

            // задача по строкам (транспонируем)
            var XCenteredT = TwoDimensionalCCAHelper.TransposeMatrices(XCentered);
            var YCenteredT = TwoDimensionalCCAHelper.TransposeMatrices(YCentered);
            var (CxxCol, CyyCol, CxyCol) = TwoDimensionalCCAHelper.ComputeRowCovariances(XCenteredT, YCenteredT, n); // находим матрицу ковариации Cxy для строк
            var (V, Z, eigenvalsCol, eigenvecsCol) = TwoDimensionalPLSHelper.SolvePLSColProblem( CxyCol, numComponentsCols); //применяем NIPALS для нахождения собств значений и векторов

            var XProjections = TwoDimensionalCCAHelper.ComputeProjections(XCentered, U, V); //проецируем
            var YProjections = TwoDimensionalCCAHelper.ComputeProjections(YCentered, W, Z);

            return new TwoDimensionalPLSResult
            {
                XProjections = XProjections,
                YProjections = YProjections,
                XRowTransform = U.ToListMatrix(),
                XColTransform = V.ToListMatrix(),
                YRowTransform = W.ToListMatrix(),
                YColTransform = Z.ToListMatrix(),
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
}