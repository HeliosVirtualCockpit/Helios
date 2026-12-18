//  Copyright 2014 Craig Courtney
//  Copyright 2020 Ammo Goettsch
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

namespace GadrocsWorkshop.Helios.ComponentModel
{
    using System;

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class HeliosPropertyEditorAttribute : HeliosEditorAttribute
    {
        /// <param name="typeIdentifier">type Identifier for one of the controls for which this property editor should be displayed</param>
        /// <param name="category">display name used for this editor section in the ui</param>
        /// <param name="regexPattern">indicates that the typeIdentifier is a regex pattern</param>
        public HeliosPropertyEditorAttribute(string typeIdentifier, string category, bool regexPattern = false) : base(category)
        {
            TypeIdentifier = typeIdentifier;
            IsPattern = regexPattern;
        }

        public string TypeIdentifier { get; set; }
        public bool IsPattern { get; set; }
    }
}
