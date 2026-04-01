using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DCCAPLSR_ver2._0
{
    public class TwoDimensionalPLSResult
    {
        public List<List<List<double>>> XProjections { get; set; }
        public List<List<List<double>>> YProjections { get; set; }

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
}
