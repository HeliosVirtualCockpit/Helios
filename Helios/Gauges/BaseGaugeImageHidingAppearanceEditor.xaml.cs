//  Copyright 2014 Craig Courtney
//  Copyright 2026 Helios Contributors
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

namespace GadrocsWorkshop.Helios.Controls
{
    using GadrocsWorkshop.Helios.ComponentModel;
    using GadrocsWorkshop.Helios.Windows.Controls;
    using System;
    using System.Globalization;
    using System.Windows;
    using System.Windows.Data;

    /// <summary>
    /// Interaction logic for ImageAppearanceEditor.xaml
    /// </summary>
    [HeliosPropertyEditor(@"Helios\.[A-Z0-9]+\.(Gauges\.)?(Instruments\.)?IAS\.?((CO)*PILOT)?(WSO)?(PLT)?(CPG)?$", "Appearance", true)]
    [HeliosPropertyEditor(@"Helios\.[A-Z0-9]+\.(Gauges\.)?(Instruments\.)?\w{2}I\.?((CO)?PILOT)?(WSO)?(PLT)?(CPG)?$", "Appearance", true)]
    [HeliosPropertyEditor(@"Helios\.[A-Z0-9]+\.(Gauges\.)?(Instruments\.)?A[Oo]A\.?((CO)?PILOT)?(WSO)?(PLT)?(CPG)?$", "Appearance", true)]
    [HeliosPropertyEditor(@"Helios\.[A-Z0-9]+\.(Gauges\.)?(Instruments\.)?FAT\.?((CO)?PILOT)?(WSO)?(PLT)?(CPG)?$", "Appearance", true)]
    [HeliosPropertyEditor(@"Helios\.[A-Z0-9]+\.(Gauges\.)?(Instruments\.)?\w*Alt\w*\.?((CO)?PILOT)?(WSO)?(PLT)?(CPG)?$", "Appearance", true)]
    [HeliosPropertyEditor(@"Helios\.(Gauges\.)?(Instruments\.)?\.[A-Z0-9]+\.?((CO)?PILOT)?(WSO)?(PLT)?(CPG)?$", "Appearance", true)]

    public partial class BaseGaugeImageHidingAppearanceEditor : HeliosPropertyEditor
    {
        public BaseGaugeImageHidingAppearanceEditor()
        {
            InitializeComponent();
        }
        private void GaugeImageHider_GotFocus(object sender, RoutedEventArgs e)
        {

        }

    }
    public class AdvancedImageVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType,
                      object parameter, CultureInfo culture)
        {
            if (values.Length < 2)
                return Visibility.Collapsed;

            bool advanced = values[0] is bool isChecked && isChecked;
            int numImages = values[1] is int count ? count : 0;

            // Optional parameter allows checking NumImages alone.
            if (parameter?.ToString() == "NumImagesOnly")
                return numImages > 0 ? Visibility.Visible : Visibility.Collapsed;

            return advanced && numImages > 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes,
                                    object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
