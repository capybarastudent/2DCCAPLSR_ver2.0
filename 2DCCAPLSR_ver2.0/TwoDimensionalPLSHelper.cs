using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace _2DCCAPLSR_ver2._0
{
    internal static class TwoDimensionalPLSHelper
    {
        public static (Matrix<double> A, Matrix<double> B, List<double> eigenvalues, List<Matrix<double>> eigenvectors)
                   SolvePLSRowProblem(Matrix<double> Cxy, int numComponents)
        {
            //реализация алгоритма NIPALS
            //суть алгоритма получить собственные вектора и значения максимизирующие ковариацию без матричных преобразований
            //вычисления путем приближения каждой компоненты определенное кол-во итераций(1000)
            //на входе матрица ковариации между X и Y
            //на выходе матрицы преобразований для строк/столбцов X, Y
            int p = Cxy.RowCount;          // размерность пространства строк 
            int maxComponents = Math.Min(p, numComponents > 0 ? numComponents : p);
            if (maxComponents <= 0)
                return (null, null, new List<double>(), new List<Matrix<double>>());

            // Копируем матрицу для обнуления извлеченных компонентов
            var M = Cxy.Clone();

            var A_cols = new List<Vector<double>>();
            var B_cols = new List<Vector<double>>();
            var eigenvals = new List<double>();
            var eigenvecs = new List<Matrix<double>>();

            const double tolerance = 1e-10;
            const int maxIter = 1000;

            for (int comp = 0; comp < maxComponents; comp++)
            {
                // Инициализация w случайным вектором (нормализованным)
                var w = Vector<double>.Build.Random(p);
                w = w.Normalize(2);

                double delta = double.MaxValue;
                Vector<double> u_old = null;

                for (int iter = 0; iter < maxIter && delta > tolerance; iter++)
                {
                    // u = M * w
                    var u = M * w;//кандидат в собственные вектора столбцов
                    double normU = u.L2Norm(); //нормализация (x-xср)^2
                    if (normU < tolerance) break; // если норма вектора ниже порогового значения, матрица будет вырождена
                    u = u / normU;

                    // w = M^T * u
                    var w_new = M.Transpose() * u;  //кандидат в собственные вектора строк
                    double normW = w_new.L2Norm();
                    if (normW < tolerance) break;
                    w_new = w_new / normW;

                    // Проверка сходимости по u
                    if (u_old != null)
                        delta = (u - u_old).L2Norm();
                    u_old = u.Clone();
                    w = w_new;
                }

                // После сходимости вычисляем собственное значение
                var L = u_old;
                var w_final = w;
                double eigenValue = (L.ToRowMatrix() * M * w_final.ToColumnMatrix())[0, 0];

                // Сохраняем компоненту
                A_cols.Add(L);
                B_cols.Add(w_final);
                eigenvals.Add(eigenValue);
                eigenvecs.Add(L.ToColumnMatrix());

                // обнуления извлеченных компонентов: M = M - s * u * w^T
                M -= eigenValue * L.OuterProduct(w_final); //удаление вклада извлеченной компоненты
                //обеспечивает ортогональность последующих компонент
            }

            // Формируем выходные матрицы
            var A = DenseMatrix.OfColumnVectors(A_cols); //составляются из сохраненных векторов-столбцов
            var B = DenseMatrix.OfColumnVectors(B_cols);

            // Сортируем компоненты по убыванию сингулярных чисел 
            var indices = eigenvals.Select((val, idx) => (val, idx))
                                   .OrderByDescending(x => x.val)
                                   .Select(x => x.idx)
                                   .ToList();
            if (indices.Count != eigenvals.Count || indices.Any(i => i != indices.OrderBy(x => x).First()))
            {
                // Если порядок нарушен, переупорядочиваем
                eigenvals = indices.Select(i => eigenvals[i]).ToList();
                eigenvecs = indices.Select(i => eigenvecs[i]).ToList();
                A = DenseMatrix.OfColumnVectors(indices.Select(i => A_cols[i]));
                B = DenseMatrix.OfColumnVectors(indices.Select(i => B_cols[i]));
            }

            return (A, B, eigenvals, eigenvecs);
        }

        // Аналогично для столбцов
        public static (Matrix<double> V, Matrix<double> Z, List<double> eigenvalues, List<Matrix<double>> eigenvectors) SolvePLSColProblem(
             Matrix<double> CxyCol,
            int numComponents)
        {
            return SolvePLSRowProblem( CxyCol, numComponents);
        }

    }
}
