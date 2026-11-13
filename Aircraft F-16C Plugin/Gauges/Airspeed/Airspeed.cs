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

namespace GadrocsWorkshop.Helios.Gauges.F_16.Airspeed
{
    using GadrocsWorkshop.Helios.ComponentModel;
    using System;
    using System.Windows;

    [HeliosControl("Helios.F16.Airspeed", "Airspeed", "F-16", typeof(GaugeRenderer), HeliosControlFlags.NotShownInUI)]
    public class Airspeed : BaseGauge
    {
        private const double MachReleaseThreshold = 0.515d;
        private const double MachReattachThreshold = 0.510d;

        private bool _machReleased;

        private HeliosValue _airspeed;
        private HeliosValue _mach;
        private HeliosValue _telemetryMach;
        private HeliosValue _indexBug;
        private HeliosValue _vnePointer;

        private GaugeNeedle _machRing;
        private GaugeNeedle _needle;
        private GaugeNeedle _indexBugNeedle;
        private GaugeNeedle _vnePointerNeedle;

        private CalibrationPointCollectionDouble _needleCalibration;

        public Airspeed()
            : base("Airspeed", new Size(364, 376))
        {
            Components.Add(new GaugeImage("{F-16C}/Gauges/Airspeed/asi_faceplate.xaml", new Rect(32d, 38d, 300d, 300d)));

            _machRing = new GaugeNeedle("{F-16C}/Gauges/Airspeed/asi_inner_faceplate.xaml",
                new Point(182d, 188d), new Size(188d, 188d), new Point(94d, 94d), 0d);
            Components.Add(_machRing);

            _indexBugNeedle = new GaugeNeedle("{F-16C}/Gauges/Airspeed/asi_index_bug.xaml",
                new Point(182d, 188d), new Size(300d, 300d), new Point(150d, 150d), 0d);
            Components.Add(_indexBugNeedle);

            _vnePointerNeedle = new GaugeNeedle("{F-16C}/Gauges/Airspeed/asi_vne_pointer.xaml",
               new Point(182d, 188d), new Size(300d, 300d), new Point(150d, 150d), 0d);
            Components.Add(_vnePointerNeedle);

            _needleCalibration = new CalibrationPointCollectionDouble(0d, 0d, 850d, 346.5d);
            _needleCalibration.Add(new CalibrationPointDouble(80d, 27d));
            _needleCalibration.Add(new CalibrationPointDouble(100d, 38.5d));
            _needleCalibration.Add(new CalibrationPointDouble(200d, 139d));
            _needleCalibration.Add(new CalibrationPointDouble(250d, 165d));
            _needleCalibration.Add(new CalibrationPointDouble(300d, 190.3d));
            _needleCalibration.Add(new CalibrationPointDouble(350d, 209.4));
            _needleCalibration.Add(new CalibrationPointDouble(400d, 230.2d));
            _needleCalibration.Add(new CalibrationPointDouble(500d, 262.4d));
            _needleCalibration.Add(new CalibrationPointDouble(600d, 289.1d));
            _needleCalibration.Add(new CalibrationPointDouble(700d, 314.5d));

            _needle = new GaugeNeedle("{F-16C}/Gauges/Airspeed/asi_needle.xaml",
                new Point(182d, 188d), new Size(300d, 300d), new Point(150d, 150d), -90d);
            Components.Add(_needle);

            Components.Add(new GaugeImage("{F-16C}/Gauges/Common/f16_gauge_bezel.png", new Rect(0d, 0d, 364d, 376d)));

            _airspeed = new HeliosValue(this, new BindingValue(0d), "", "indicated air speed", "Current airspeed of the aircraft.", "", BindingValueUnits.Knots);
            _airspeed.Execute += Airspeed_Execute;
            Actions.Add(_airspeed);

            _vnePointer = new HeliosValue(this, new BindingValue(0d), "", "max airspeed", "Vne pointer input 0..850 knots.", "", BindingValueUnits.Knots);
            _vnePointer.Execute += VnePointer_Execute;
            Actions.Add(_vnePointer);

            _mach = new HeliosValue(this, new BindingValue(0d), "", "mach", "Mach input in normalized 0..1 form used for ring offset.", "", BindingValueUnits.Numeric);
            _mach.Execute += Mach_Execute;
            Actions.Add(_mach);

            _telemetryMach = new HeliosValue(this, new BindingValue(0d), "", "simulator telemetry mach", "Mach from simulator telemetry used for release/reattach gating.", "", BindingValueUnits.Numeric);
            _telemetryMach.Execute += TelemetryMach_Execute;
            Actions.Add(_telemetryMach);

            _indexBug = new HeliosValue(this, new BindingValue(0d), "", "set airspeed", "Index bug input in normalized 0..1 form.", "", BindingValueUnits.Numeric);
            _indexBug.Execute += IndexBug_Execute;
            Actions.Add(_indexBug);
            
           
        }

        private static double Turns(double value)
        {
            return value * 360d;
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private void UpdateMachRingRotation()
        {
            double telemetryMach = _telemetryMach.Value.DoubleValue;

            // Hysteresis to avoid chatter around the release point
            if (!_machReleased && telemetryMach >= MachReleaseThreshold)
            {
                _machReleased = true;
            }
            else if (_machReleased && telemetryMach <= MachReattachThreshold)
            {
                _machReleased = false;
            }

            if (!_machReleased)
            {
                // Ring follows IAS needle until released
                _machRing.Rotation = _needle.Rotation;
                return;
            }

            // Mach input is expected to be normalized 0..1
            // Example: 0.0 = full turn, 0.5 = half turn, 1.0 = zero offset
            double machValue = Clamp(_mach.Value.DoubleValue, 0d, 1d);

            // This creates a turn-based offset from the IAS needle
            double offsetDegrees = Turns(1d - machValue);
            _machRing.Rotation = _needle.Rotation - offsetDegrees + 15d;

          
        }

        private void Airspeed_Execute(object action, HeliosActionEventArgs e)
        {
            _airspeed.SetValue(e.Value, e.BypassCascadingTriggers);
            _needle.Rotation = _needleCalibration.Interpolate(_airspeed.Value.DoubleValue);
            UpdateMachRingRotation();
        }

        private void Mach_Execute(object action, HeliosActionEventArgs e)
        {
            _mach.SetValue(e.Value, e.BypassCascadingTriggers);
            UpdateMachRingRotation();
        }

        private void TelemetryMach_Execute(object action, HeliosActionEventArgs e)
        {
            _telemetryMach.SetValue(e.Value, e.BypassCascadingTriggers);
            UpdateMachRingRotation();
        }
        private void IndexBug_Execute(object action, HeliosActionEventArgs e)
        {
            _indexBug.SetValue(e.Value, e.BypassCascadingTriggers);
            _indexBugNeedle.Rotation = Turns(Clamp(_indexBug.Value.DoubleValue, 0d, 1d));
        }
        private void VnePointer_Execute(object action, HeliosActionEventArgs e)
        {
            _vnePointer.SetValue(e.Value, e.BypassCascadingTriggers);
            _vnePointerNeedle.Rotation = _needleCalibration.Interpolate(_vnePointer.Value.DoubleValue);
        }
    }
}