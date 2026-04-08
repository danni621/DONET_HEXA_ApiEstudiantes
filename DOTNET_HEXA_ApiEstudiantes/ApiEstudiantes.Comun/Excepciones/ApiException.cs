using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Comun.Excepciones
{
    public class ApiException : Exception
    {
        public ApiException() : base() { }

        public ApiException(string mensaje) : base(mensaje) { }

        public ApiException(string mensaje, params object[] args) : base(String.Format(CultureInfo.CurrentCulture, mensaje, args))
        {
        }
    }
}
