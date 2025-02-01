using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class MonteCarloSimulation
    {
        public bool Enabled { get; set; } = false;
        public int NumSamples { get; set; } = 220000;
        public double Value { get; set; } = 0;
        public double StandardDeviation { get; set; } = 0;
        public double StandardUncertainy { get; set; } = 0;
        public double ExpandedUncertainy { get; set; } = 0;
        public double CoverageMin { get; set; } = 0;
        public double CoverageMax { get; set;} = 0;
        public double CoverageFactor { get; set; } = 0;
        public double CapabilityLimit { get; set; } = 1;
        public double CapabilityIndex { get; set; } = 0;
        public bool CapabilityAccept { get; set; } = true;
        public double CompliancePInside { get; set; } = 1;
        public double CompliancePOutside { get; set; } = 0;
        public bool ComplianceAccept { get; set; } = true;
        public double Minimum {  get; set; } = 0;
        public double Maximum { get; set; } = 0;
        public double Median { get; set; } = 0;
        public double Mean { get; set; } = 0;
        public List<double> Values { get; set; } = new List<double>();
        public List<double> Frequencies { get; set; }= new List<double>();



    }
}
