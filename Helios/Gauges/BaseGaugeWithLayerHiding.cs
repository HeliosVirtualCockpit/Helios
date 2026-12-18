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

namespace GadrocsWorkshop.Helios.Gauges
{
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Windows;
    using System.Xml;
    using GadrocsWorkshop.Helios.Controls.Capabilities;


    public class BaseGaugeWithLayerHiding: BaseGauge, IGaugeImageHider    {
        private int _numHhiddenGaugeImages = 0;

        protected BaseGaugeWithLayerHiding(string name, Size nativeSize)
            : base(name, nativeSize)
        {
        }

        #region Properties
        public int NumHiddenImages
        {
            get => _numHhiddenGaugeImages;
            set
            {
                if (_numHhiddenGaugeImages != value)
                {
                    _numHhiddenGaugeImages = value;
                    HideGaugeImage(_numHhiddenGaugeImages);
                }
            }
        }
        public int NumImages
        {
            get
            {
                int countGaugeImages = 0;
                foreach (GaugeComponent ic in Components)
                {
                    if (ic is GaugeImage gImage)
                    {
                        countGaugeImages++;
                    }
                }
                return countGaugeImages;
            }

        }
        public bool IsGaugeHider { 
            get => true; 
        }
    # endregion
        private void HideGaugeImage(int numHiddenImages)
        {
            for (int i = Components.Count - 1; i >= 0; i--)
            {
                if (Components[i] is GaugeImage gi)
                {
                    gi.IsHidden = numHiddenImages-- > 0;
                }
            }
        }

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);
                TypeConverter ic = TypeDescriptor.GetConverter(typeof(int));
                if (NumHiddenImages > 0)
                {
                    writer.WriteElementString("CountOfHiddenImages", ic.ConvertToString(null, CultureInfo.InvariantCulture, NumHiddenImages));
                }
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);
                TypeConverter ic = TypeDescriptor.GetConverter(typeof(int));

                if (reader.Name.Equals("CountOfHiddenImages"))
                {
                    NumHiddenImages = (int)ic.ConvertFromString(null, CultureInfo.InvariantCulture, reader.ReadElementString("CountOfHiddenImages"));
                }
        }

    }
}
