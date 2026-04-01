using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace _2DCCAPLSR_ver2._0
{
    internal static class TwoDimensionalCCAHelper
    {
        public static List<List<double>> ComputeMeanMatrix(List<List<List<double>>> matrices) //метод считает среднюю матрицу для списка матриц
        {
            int rows = matrices[0].Count;
            int cols = matrices[0][0].Count;
            double[,] sum = new double[rows, cols];
            int n = matrices.Count;

            foreach (var mat in matrices)
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        sum[i, j] += mat[i][j]; //суммируем все элементы в массив, получается матрица той же размерности, где каждый элемент сумма всех элементов входных матриц

            var mean = new List<List<double>>(rows);
            for (int i = 0; i < rows; i++)
            {
                var row = new List<double>(cols);
                for (int j = 0; j < cols; j++)
                    row.Add(sum[i, j] / n); //делим на колличество матриц
                mean.Add(row);
            }
            return mean;
        }

        public static List<List<List<double>>> CenterMatrices( //метод вычитающий среднюю матрицу из каждой матрицы в входном списке
            List<List<List<double>>> matrices,
            List<List<double>> mean)
        {
            int rows = matrices[0].Count;
            int cols = matrices[0][0].Count;
            var centered = new List<List<List<double>>>(matrices.Count);

            foreach (var mat in matrices) //для каждой матрицы в списке входных матриц
            {
                var centeredMat = new List<List<double>>(rows); //создаем новую матрицу той же размерности
                for (int i = 0; i < rows; i++)
                {
                    var row = new List<double>(cols);
                    for (int j = 0; j < cols; j++)
                        row.Add(mat[i][j] - mean[i][j]);// идем по столбцам
                    centeredMat.Add(row);
                }
                centered.Add(centeredMat);
            }
            return centered;
        }

        public static (Matrix<double> Cxx, Matrix<double> Cyy, Matrix<double> Cxy) ComputeRowCovariances(
            //метод реализующий нахождения ковариационных матриц
            //считает матрицы ковариаций Cxx, Cyy, Cxy
            //Cyx не нужно т.к это транспонированная Cxy
            //на входе уже центрированные матрицы X и Y
            List<List<List<double>>> X,
            List<List<List<double>>> Y,
            int n)
        {
            int rows = X[0].Count;
            Matrix<double> Cxx = DenseMatrix.Create(rows, rows, 0.0);
            Matrix<double> Cyy = DenseMatrix.Create(rows, rows, 0.0);
            Matrix<double> Cxy = DenseMatrix.Create(rows, rows, 0.0);

            for (int k = 0; k < n; k++)
            {
                var xMat = X[k].ToMathNetMatrix(); //приводим входные матрицы к типу Matrix<double>
                var yMat = Y[k].ToMathNetMatrix();

                Cxx += xMat * xMat.Transpose(); // вычисляем произведение по формуле ковариации
                Cyy += yMat * yMat.Transpose(); // т.к матрицы центрированны, получается (X^T * X) * (1/n-1)
                Cxy += xMat * yMat.Transpose();
            }

            double factor = 1.0 / (n - 1);
            Cxx *= factor; // по формуле * (1/n-1)
            Cyy *= factor;
            Cxy *= factor;

            return (Cxx, Cyy, Cxy);
        }

        public static List<List<List<double>>> TransposeMatrices(List<List<List<double>>> matrices) //метод который транспонирует список матриц
        {
            int rows = matrices[0].Count;
            int cols = matrices[0][0].Count;
            var result = new List<List<List<double>>>(matrices.Count);

            foreach (var mat in matrices)
            {
                var transposed = new List<List<double>>(cols);
                for (int j = 0; j < cols; j++)
                {
                    var newRow = new List<double>(rows);
                    for (int i = 0; i < rows; i++)
                        newRow.Add(mat[i][j]);//преобразуем строки в столбцы
                    transposed.Add(newRow);//добавляем в конец
                }
                result.Add(transposed);
            }
            return result;
        }

        public static (Matrix<double> A, Matrix<double> B, List<double> eigenvalues, List<Matrix<double>> eigenvectors) SolveGeneralizedEigenProblem(
            Matrix<double> Cxx,
            Matrix<double> Cyy,
            Matrix<double> Cxy,
            int numComponents)
        //метод нахождения собственных векторов, собственных значений и матриц преобразований для столбцов, из Rx =  Cxx^-1 * Cxy * Cyy^-1 * Cyx
        // и Ry = (Cyx * Cxx) / (Cyy * Cxy)
        {
            var invCxx = Cxx.Inverse();
            var invCyy = Cyy.Inverse();//-1 степень для матриц
            //var invCyy = Cyy.PseudoInverse();
            //var invCxx = Cxx.PseudoInverse();
            var M = invCxx * Cxy * invCyy * Cxy.Transpose(); //решаем для X

            var evdM = M.Evd(Symmetricity.Symmetric); //декомпозиция на собственные значения и вектора
            var eigenvaluesM = evdM.EigenValues.Select(c => c.Real).ToList();
            var eigenvectorsM = evdM.EigenVectors.EnumerateColumns()
                                  .Select(v => v.ToColumnMatrix())
                                  .ToList();

            var indices = Enumerable.Range(0, eigenvaluesM.Count)
                                    .OrderByDescending(i => eigenvaluesM[i])
                                    .ToList();
            eigenvaluesM = indices.Select(i => eigenvaluesM[i]).ToList();
            eigenvectorsM = indices.Select(i => eigenvectorsM[i]).ToList();

            int takeM = numComponents > 0 ? Math.Min(numComponents, eigenvaluesM.Count) : eigenvaluesM.Count; //если собственных значений меньше чем колличество компонент, берем все что есть
            eigenvaluesM = eigenvaluesM.Take(takeM).ToList();
            eigenvectorsM = eigenvectorsM.Take(takeM).ToList();

            var A = DenseMatrix.OfColumnVectors(eigenvectorsM.Select(m => m.Column(0)).ToList()); //матрица преобразований для строк




            var W = invCyy * Cxy.Transpose() * invCxx * Cxy;
            var evdW = W.Evd(Symmetricity.Symmetric);
            var eigenvaluesW = evdW.EigenValues.Select(c => c.Real).ToList();
            var eigenvectorsW = evdW.EigenVectors.EnumerateColumns()
                                  .Select(v => v.ToColumnMatrix())
                                  .ToList();
            eigenvaluesW = indices.Select(i => eigenvaluesW[i]).ToList();
            eigenvectorsW = indices.Select(i => eigenvectorsW[i]).ToList();
            int takeW = numComponents > 0 ? Math.Min(numComponents, eigenvaluesW.Count) : eigenvaluesW.Count; //если собственных значений меньше чем колличество компонент, берем все что есть
            eigenvaluesM = eigenvaluesW.Take(takeW).ToList();
            eigenvectorsM = eigenvectorsW.Take(takeW).ToList();

             var Bout = DenseMatrix.OfColumnVectors(eigenvectorsW.Select(m => m.Column(0)).ToList());
            //матрица преобразований для столбцов, получаем решение для Y доманожая на Сyy^-1 и Cyx
            //из понимания того что собственные значения будут одинаковыми, можно снизить вычисления находя решение для Y через X
            
            
            
            
            
            
            var B = invCyy * Cxy.Transpose() * A;
            return (A, B, eigenvaluesM, eigenvectorsM);
        }
        
        public static List<List<List<double>>> ComputeProjections(
            //метод процеирующий центрированную матрицу в пространство матриц преобразования A, B
            List<List<List<double>>> centered,
            Matrix<double> A,
            Matrix<double> B)
        {
            var projections = new List<List<List<double>>>(centered.Count);
            foreach (var mat in centered)
            {
                var matrix = mat.ToMathNetMatrix();
                var proj = A.Transpose() * matrix * B;
                projections.Add(proj.ToListMatrix());
            }
            return projections;
        }
    }
}