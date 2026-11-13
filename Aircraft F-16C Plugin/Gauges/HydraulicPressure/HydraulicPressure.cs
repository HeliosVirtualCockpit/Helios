//  Copyright 2014 Craig Courtney
//    
//  Helios is free software: you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation, either version 3 of the License, or
//  (at your option) any later version.
//
//  Helios is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program.  If not, see <http://www.gnu.org/licenses/>.

namespace GadrocsWorkshop.Helios.Gauges.F_16.HydraulicPressure
{
    using GadrocsWorkshop.Helios.ComponentModel;
    using System;
    using System.Windows;

    [HeliosControl("Helios.F16.HydraulicPressure", "Hydraulic Pressure", "F-16", typeof(GaugeRenderer), HeliosControlFlags.NotShownInUI)]
    public class HydraulicPressure : BaseGauge
    {
        private HeliosValue _hydraulicPressure;
        private GaugeNeedle _needle;
        private CalibrationPointCollectionDouble _needleCalibration;

        public HydraulicPressure()
            : base("Hydraulic Pressure", new Size(360, 360))
        {
            _needleCalibration = new CalibrationPointCollectionDouble(0d, 0d, 4000d, 320d);
            _needleCalibration.Add(new CalibrationPointDouble(1200d, 80d));
            _needleCalibration.Add(new CalibrationPointDouble(1980d, 160d));
            _needleCalibration.Add(new CalibrationPointDouble(2780d, 240d));

            Components.Add(new GaugeImage("{F-16C}/Gauges/HydraulicPressure/hydraulic_faceplate.xaml", new Rect(30d, 30d, 300d, 300d)));

            _needle = new GaugeNeedle("{F-16C}/Gauges/HydraulicPressure/hydraulic_needle.xaml", new Point(180d, 180d), new Size(80d, 154d), new Point(40d, 114d), 110d);
            _needle.Rotation = _needleCalibration.Interpolate(0);
            Components.Add(_needle);

            Components.Add(new GaugeImage("{F-16C}/Gauges/Common/f16_engine_bezel.png", new Rect(0d, 0d, 360d, 360d)));

            _hydraulicPressure = new HeliosValue(this, new BindingValue(0d), "", "hydraulic pressure", "Current hydraulic pressure.", "PSI Value (0-4000)", BindingValueUnits.PoundsPerSquareInch);
            _hydraulicPressure.Execute += new HeliosActionHandler(HydraulicPressure_Execute);
            Actions.Add(_hydraulicPressure);
        }

        void HydraulicPressure_Execute(object action, HeliosActionEventArgs e)
        {
            _needle.Rotation = _needleCalibration.Interpolate(e.Value.DoubleValue);
        }
    }
}
