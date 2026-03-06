using System;
using System.Collections.Generic;
using Dinet.DAL;
using Dinet.Entidades;

namespace Dinet.BLL
{
    public class MovInventarioBLL
    {
        private MovInventarioDAL dal = new MovInventarioDAL();

        public List<MovInventario> Listar(DateTime? start = null, DateTime? end = null, string tipo = null, string nroDoc = null)
        {
            return dal.Listar(start, end, tipo, nroDoc);
        }

        public bool Insertar(MovInventario e)
        {
            // Validaciones básicas de negocio podrían ir aquí
            if (string.IsNullOrEmpty(e.COD_CIA) || string.IsNullOrEmpty(e.NRO_DOCUMENTO))
                return false;

            return dal.Insertar(e);
        }

        public bool Actualizar(MovInventario e)
        {
            return dal.Actualizar(e);
        }

        public bool Eliminar(string codCia, string ciaVenta, string almacen, string tipoMov, string tipoDoc, string nroDoc, string codItem)
        {
            return dal.Eliminar(codCia, ciaVenta, almacen, tipoMov, tipoDoc, nroDoc, codItem);
        }
    }
}
