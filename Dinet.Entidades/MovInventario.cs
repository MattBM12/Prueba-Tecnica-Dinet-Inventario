using System;

namespace Dinet.Entidades
{
    public class MovInventario
    {
        // Clave Primaria Compuesta
        public string COD_CIA { get; set; }
        public string COMPANIA_VENTA_3 { get; set; }
        public string ALMACEN_VENTA { get; set; }
        public string TIPO_MOVIMIENTO { get; set; }
        public string TIPO_DOCUMENTO { get; set; }
        public string NRO_DOCUMENTO { get; set; }
        public string COD_ITEM_2 { get; set; }

        // Otros campos
        public string PROVEEDOR { get; set; }
        public string ALMACEN_DESTINO { get; set; }
        public int? CANTIDAD { get; set; }
        public string DOC_REF_1 { get; set; }
        public string DOC_REF_2 { get; set; }
        public string DOC_REF_3 { get; set; }
        public string DOC_REF_4 { get; set; }
        public string DOC_REF_5 { get; set; }
        public DateTime? FECHA_TRANSACCION { get; set; }
    }
}
