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

namespace GadrocsWorkshop.Helios.Gauges.F_16.VVI
{
    using GadrocsWorkshop.Helios.ComponentModel;
    using System;
    using System.Windows;
    using System.Windows.Media;

    [HeliosControl("Helios.F16.VVI", "VVI", "F-16", typeof(GaugeRenderer), HeliosControlFlags.NotShownInUI)]
    public class VVI : BaseGauge
    {
      
        private HeliosValue _verticalVelocity;
    
        private GaugeNeedle _vviTape;
        private CalibrationPointCollectionDouble _tapeCalibration;
        

        public VVI()
            : base("VVI", new Size(220, 452))
        {
            _tapeCalibration = new CalibrationPointCollectionDouble(-1d, 960d, 1d, -740d);
            _tapeCalibration.Add(new CalibrationPointDouble(0d, 0d));
            _tapeCalibration.Add(new CalibrationPointDouble(-0.77d, 742));

            


            _vviTape = new GaugeNeedle("{F-16C}/Gauges/VVI/vvi_tape.xaml", new Point(110, 226), new Size(102, 2254), new Point(51, 1046));
            _vviTape.Clip = new RectangleGeometry(new Rect(55d, 86d, 130d, 280d));
            Components.Add(_vviTape);

           

            Components.Add(new GaugeImage("{F-16C}/Gauges/VVI/vvi_faceplate.xaml", new Rect(0, 0, 220, 452)));

            Components.Add(new GaugeImage("{F-16C}/Gauges/VVI/vvi_bezel.png", new Rect(0, 0, 220, 452)));

         

            _verticalVelocity = new HeliosValue(this, new BindingValue(0d), "", "vertical velocity", "Current", "", BindingValueUnits.Numeric);
            _verticalVelocity.Execute += new HeliosActionHandler(VerticalVelocity_Execute);
            Actions.Add(_verticalVelocity);
            Values.Add(_verticalVelocity);
        }

    

        private void VerticalVelocity_Execute(object action, HeliosActionEventArgs e)
        {
            _verticalVelocity.SetValue(e.Value, e.BypassCascadingTriggers);
            _vviTape.VerticalOffset = -_tapeCalibration.Interpolate(_verticalVelocity.Value.DoubleValue);
        }
    }
}
