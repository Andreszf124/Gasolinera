using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gasolinera.Models.Entidades
{
    public class Venta
    {
        // ==========================
        // Propiedades
        // ==========================

        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public Cliente Cliente { get; set; }
        public Empleado Empleado { get; set; }
        public string TipoVenta { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
        public string Estado { get; set; }

        // ==========================
        // Constructor vacío
        // ==========================

        public Venta()
        {

        }

        // ==========================
        // Constructor con parámetros
        // ==========================

        public Venta(int idVenta, DateTime fecha, Cliente cliente,
                     Empleado empleado, string tipoVenta,
                     decimal subtotal, decimal descuento,
                     decimal impuesto, decimal total,
                     string metodoPago, string estado)
        {
            IdVenta = idVenta;
            Fecha = fecha;
            Cliente = cliente;
            Empleado = empleado;
            TipoVenta = tipoVenta;
            Subtotal = subtotal;
            Descuento = descuento;
            Impuesto = impuesto;
            Total = total;
            MetodoPago = metodoPago;
            Estado = estado;
        }

        // ==========================
        // Métodos
        // ==========================

        public bool RegistrarVenta()
        {
            // Verificar que exista un cliente
            if (Cliente == null)
            {
                throw new Exception("Debe seleccionar un cliente.");
            }

            // Verificar que exista un empleado
            if (Empleado == null)
            {
                throw new Exception("Debe seleccionar un empleado.");
            }

            // Verificar que exista un tipo de venta
            if (string.IsNullOrWhiteSpace(TipoVenta))
            {
                throw new Exception("Debe seleccionar el tipo de venta.");
            }

            // Verificar que la venta no haya sido cancelada
            if (Estado == "Cancelada")
            {
                throw new Exception("No es posible registrar una venta cancelada.");
            }

            // Calcular el total de la venta
            CalcularTotal();

            // Verificar que el total sea válido
            if (Total <= 0)
            {
                throw new Exception("El total de la venta debe ser mayor que cero.");
            }

            // Registrar la fecha y hora de la venta
            Fecha = DateTime.Now;

            // Cambiar el estado de la venta
            Estado = "Activa";

            return true;
        }

        public void CalcularTotal()
        {
            // Verificar que el subtotal sea válido
            if (Subtotal <= 0)
            {
                throw new Exception("El subtotal debe ser mayor que cero.");
            }

            // Verificar que exista un tipo de venta válido
            if (TipoVenta != "Combustible" && TipoVenta != "Productos")
            {
                throw new Exception("Debe seleccionar un tipo de venta válido.");
            }

            /*
             * Regla del negocio:
             * - En la venta de combustible NO se aplica descuento
             *   ni impuesto adicional, ya que el impuesto viene
             *   incluido en el precio del combustible.
             *
             * - En la venta de productos sí puede aplicarse
             *   descuento e impuesto.
             */

            // Venta de combustible
            if (TipoVenta == "Combustible")
            {
                Total = Subtotal;
                return;
            }

            // Venta de productos
            if (TipoVenta == "Productos")
            {
                // Validar descuento
                if (Descuento < 0)
                {
                    throw new Exception("El descuento no puede ser negativo.");
                }

                if (Descuento > Subtotal)
                {
                    throw new Exception("El descuento no puede ser mayor que el subtotal.");
                }

                // Validar impuesto
                if (Impuesto < 0)
                {
                    throw new Exception("El impuesto no puede ser negativo.");
                }

                // Calcular el total
                Total = (Subtotal - Descuento) + Impuesto;
            }
        }

        public decimal ProcesarPago(decimal montoRecibido)
        {
            // Validar método de pago
            if (MetodoPago != "Efectivo" && MetodoPago != "Tarjeta")
            {
                throw new Exception("Debe seleccionar un método de pago válido.");
            }

            // Verificar que exista un total válido
            if (Total <= 0)
            {
                throw new Exception("Debe calcular primero el total de la venta.");
            }

            // Pago en efectivo
            if (MetodoPago == "Efectivo")
            {
                if (montoRecibido < Total)
                {
                    throw new Exception("El monto recibido es insuficiente.");
                }

                // Calcular el vuelto
                decimal vuelto = montoRecibido - Total;

                return vuelto;
            }

            // Pago con tarjeta
            if (MetodoPago == "Tarjeta")
            {
                if (montoRecibido != Total)
                {
                    throw new Exception("El monto cobrado con tarjeta debe ser igual al total de la venta.");
                }

                // No existe vuelto cuando el pago es con tarjeta
                return 0;
            }

            return 0;
        }

        public bool CancelarVenta()
        {
            // Verificar si la venta ya fue cancelada
            if (Estado == "Cancelada")
            {
                throw new Exception("La venta ya fue cancelada.");
            }

            // Cambiar el estado
            Estado = "Cancelada";

            return true;
        }
    }
}