
using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace _2DCCAPLSR_ver2._0
{
    public static class MatrixHelper
    {

        public static Matrix<double> ToMathNetMatrix(this List<List<double>> source)
        {
            int rows = source.Count;
            int cols = source[0].Count;
            var matrix = DenseMatrix.Create(rows, cols, 0.0);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = source[i][j];
            return matrix;
        }

        public static List<List<double>> ToListMatrix(this Matrix<double> source)
        {
            int rows = source.RowCount;
            int cols = source.ColumnCount;
            var result = new List<List<double>>(rows);
            for (int i = 0; i < rows; i++)
            {
                var row = new List<double>(cols);
                for (int j = 0; j < cols; j++)
                    row.Add(source[i, j]);
                result.Add(row);
            }
            return result;
        }

        public static Matrix<double> ToColumnMatrix(this Vector<double> source)
        {
            int n = source.Count;
            var matrix = DenseMatrix.Create(n, 1, 0.0);
            for (int i = 0; i < n; i++)
                matrix[i, 0] = source[i];
            return matrix;
        }

        public static List<double> ColumnMeans(List<List<double>> matrix)
        {
            ValidateMatrix(matrix);
            int rows = matrix.Count;
            int cols = matrix[0].Count;

            List<double> means = new List<double>(cols);
            for (int j = 0; j < cols; j++)
            {
                double sum = 0.0;
                for (int i = 0; i < rows; i++)
                    sum += matrix[i][j];
                means.Add(sum / rows);
            }
            return means;
        }

        public static List<double> RowMeans(List<List<double>> matrix)
        {
            ValidateMatrix(matrix);
            int rows = matrix.Count;
            int cols = matrix[0].Count;

            List<double> means = new List<double>(rows);
            for (int i = 0; i < rows; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < cols; j++)
                    sum += matrix[i][j];
                means.Add(sum / cols);
            }
            return means;
        }

        public static List<List<double>> CorrelationMatrix(List<List<double>> X, List<List<double>> Y)
        {
            ValidateMatrix(X);
            ValidateMatrix(Y);

            int rowsX = X.Count;
            int colsX = X[0].Count;
            int rowsY = Y.Count;
            int colsY = Y[0].Count;

            if (rowsX != rowsY)
                throw new ArgumentException("Матрицы X и Y должны иметь одинаковое количество строк.");

            int n = rowsX;
            List<List<double>> X_std = StandardizeColumns(X);
            List<List<double>> Y_std = StandardizeColumns(Y);

            List<List<double>> corr = MatrixMultiply(Transpose(X_std), Y_std);
            double factor = 1.0 / (n - 1);
            for (int i = 0; i < colsX; i++)
                for (int j = 0; j < colsY; j++)
                    corr[i][j] *= factor;

            return corr;
        }

        private static void ValidateMatrix(List<List<double>> matrix)
        {
            if (matrix == null || matrix.Count == 0)
                throw new ArgumentException("Матрица не должна быть пустой.");

            int cols = matrix[0].Count;
            for (int i = 1; i < matrix.Count; i++)
            {
                if (matrix[i].Count != cols)
                    throw new ArgumentException("Все строки матрицы должны иметь одинаковое количество столбцов.");
            }
        }

        private static List<List<double>> StandardizeColumns(List<List<double>> matrix)
        {
            int rows = matrix.Count;
            int cols = matrix[0].Count;

            List<List<double>> result = new List<List<double>>(rows);
            for (int i = 0; i < rows; i++)
                result.Add(new List<double>(new double[cols]));

            for (int j = 0; j < cols; j++)
            {
                double sum = 0.0;
                for (int i = 0; i < rows; i++)
                    sum += matrix[i][j];
                double mean = sum / rows;

                double variance = 0.0;
                for (int i = 0; i < rows; i++)
                {
                    double dev = matrix[i][j] - mean;
                    variance += dev * dev;
                }
                double std = Math.Sqrt(variance / (rows - 1));

                if (std == 0)
                {
                    for (int i = 0; i < rows; i++)
                        result[i][j] = 0.0;
                }
                else
                {
                    for (int i = 0; i < rows; i++)
                        result[i][j] = (matrix[i][j] - mean) / std;
                }
            }
            return result;
        }

        public static List<List<double>> Transpose(List<List<double>> matrix)
        {
            ValidateMatrix(matrix);
            int rows = matrix.Count;
            int cols = matrix[0].Count;

            List<List<double>> result = new List<List<double>>(cols);
            for (int j = 0; j < cols; j++)
            {
                result.Add(new List<double>(rows));
                for (int i = 0; i < rows; i++)
                    result[j].Add(matrix[i][j]);
            }
            return result;
        }

        public static List<List<double>> MatrixMultiply(List<List<double>> A, List<List<double>> B)
        {
            ValidateMatrix(A);
            ValidateMatrix(B);

            int m = A.Count;
            int n = A[0].Count;
            int p = B[0].Count;

            if (n != B.Count)
                throw new ArgumentException("Число столбцов A должно равняться числу строк B.");

            List<List<double>> result = new List<List<double>>(m);
            for (int i = 0; i < m; i++)
                result.Add(new List<double>(new double[p]));

            for (int i = 0; i < m; i++)
            {
                for (int k = 0; k < n; k++)
                {
                    double aik = A[i][k];
                    if (aik == 0) continue;
                    for (int j = 0; j < p; j++)
                        result[i][j] += aik * B[k][j];
                }
            }
            return result;
        }

        public static double Correlation(List<List<double>> matA, List<List<double>> matB)
        {
            // Преобразуем матрицы в одномерные списки
            var vecA = matA.SelectMany(row => row).ToList();
            var vecB = matB.SelectMany(row => row).ToList();

            if (vecA.Count != vecB.Count)
                throw new ArgumentException("Размерности матриц не совпадают");

            // Вычисляем корреляцию Пирсона
            int n = vecA.Count;
            double meanA = vecA.Average();
            double meanB = vecB.Average();

            double sumAB = 0, sumA2 = 0, sumB2 = 0;
            for (int i = 0; i < n; i++)
            {
                double da = vecA[i] - meanA;
                double db = vecB[i] - meanB;
                sumAB += da * db;
                sumA2 += da * da;
                sumB2 += db * db;
            }
            if (sumA2 == 0 || sumB2 == 0) return 0;
            return sumAB / Math.Sqrt(sumA2 * sumB2);
        }

        public static double Correlation(List<double> vecA, List<double> vecB)
        {
            if (vecA == null || vecB == null)
                throw new ArgumentNullException();
            if (vecA.Count != vecB.Count)
                throw new ArgumentException("Размеры векторов не совпадают");

            int n = vecA.Count;
            double meanA = vecA.Average();
            double meanB = vecB.Average();

            double sumAB = 0, sumA2 = 0, sumB2 = 0;
            for (int i = 0; i < n; i++)
            {
                double da = vecA[i] - meanA;
                double db = vecB[i] - meanB;
                sumAB += da * db;
                sumA2 += da * da;
                sumB2 += db * db;
            }

            if (sumA2 == 0 || sumB2 == 0) return 0;
            return sumAB / Math.Sqrt(sumA2 * sumB2);
        }
    }
}