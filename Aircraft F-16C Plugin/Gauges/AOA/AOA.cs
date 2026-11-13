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

namespace GadrocsWorkshop.Helios.Gauges.F_16.AOA
{
    using GadrocsWorkshop.Helios.ComponentModel;
    using System;
    using System.Windows;
    using System.Windows.Media;

    [HeliosControl("Helios.F16.AOA", "AOA", "F-16", typeof(GaugeRenderer), HeliosControlFlags.NotShownInUI)]
    public class AOA : BaseGauge
    {
        private HeliosValue _angleOfAttack;
        
        private GaugeNeedle _aoaNeedle;
        private CalibrationPointCollectionDouble _tapeCalibration;

        public AOA()
            : base("AOA", new Size(220, 452))
        {
            _tapeCalibration = new CalibrationPointCollectionDouble(1d, -700d, -1d, 885d);
            _tapeCalibration.Add(new CalibrationPointDouble(0d, 0d));
            _tapeCalibration.Add(new CalibrationPointDouble(-0.81d, 700));


            _aoaNeedle = new GaugeNeedle("{F-16C}/Gauges/AOA/aoa_tape.xaml", new Point(110, 226), new Size(130, 2048), new Point(65, 1024));
            _aoaNeedle.Clip = new RectangleGeometry(new Rect(55d, 86d, 130d, 280d));
            Components.Add(_aoaNeedle);

           

            Components.Add(new GaugeImage("{F-16C}/Gauges/AOA/aoa_faceplate.xaml", new Rect(0, 0, 220, 452)));

            Components.Add(new GaugeImage("{F-16C}/Gauges/AOA/aoa_bezel.png", new Rect(0, 0, 220, 452)));

            

            _angleOfAttack = new HeliosValue(this, new BindingValue(0d), "", "angle of attack", "Current angle of attack", "", BindingValueUnits.Numeric);
            _angleOfAttack.Execute += new HeliosActionHandler(AngleOfAttack_Execute);
            Actions.Add(_angleOfAttack);
            Values.Add(_angleOfAttack);
        }

       

        private void AngleOfAttack_Execute(object action, HeliosActionEventArgs e)
        {
            _angleOfAttack.SetValue(e.Value, e.BypassCascadingTriggers);
            _aoaNeedle.VerticalOffset = -_tapeCalibration.Interpolate(_angleOfAttack.Value.DoubleValue);
        }
    }
}
