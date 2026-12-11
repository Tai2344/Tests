using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Contratos
{
    public class ResultadoOperacion
    {
        public bool Exito { get; private set; }
        public string Mensaje { get; private set; }

        public static ResultadoOperacion Ok(string mensaje = null)
        { return new ResultadoOperacion { Exito = true, Mensaje = mensaje }; }

        public static ResultadoOperacion Error(string mensaje)
        { return new ResultadoOperacion { Exito = false, Mensaje = mensaje }; }
    }

    public class ResultadoOperacion<T>
    {
        public bool Exito { get; private set; }
        public string Mensaje { get; private set; }
        public T Datos { get; private set; }

        public static ResultadoOperacion<T> Ok(T datos, string mensaje = null)
        { return new ResultadoOperacion<T> { Exito = true, Datos = datos, Mensaje = mensaje }; }

        public static ResultadoOperacion<T> Error(string mensaje)
        { return new ResultadoOperacion<T> { Exito = false, Mensaje = mensaje }; }
    }
}