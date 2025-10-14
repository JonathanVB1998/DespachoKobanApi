using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Utils
{
    public class EnumActions
    {
        public static string GetEnumValue(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());

            var attribute = field.GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false)
                .FirstOrDefault() as System.ComponentModel.DescriptionAttribute;

            return attribute?.Description ?? value.ToString();
        }
    }
}