using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Dinet.Entidades;

namespace Dinet.DAL
{
    public class MovInventarioDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["InventarioDBCon"].ConnectionString;

        public List<MovInventario> Listar(DateTime? start = null, DateTime? end = null, string tipo = null, string nroDoc = null)
        {
            List<MovInventario> lista = new List<MovInventario>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ConsultarMovimientos", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", (object)start ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", (object)end ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoMovimiento", string.IsNullOrEmpty(tipo) ? DBNull.Value : (object)tipo);
                cmd.Parameters.AddWithValue("@NroDocumento", string.IsNullOrEmpty(nroDoc) ? DBNull.Value : (object)nroDoc);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new MovInventario
                    {
                        COD_CIA = dr["COD_CIA"].ToString(),
                        COMPANIA_VENTA_3 = dr["COMPANIA_VENTA_3"].ToString(),
                        ALMACEN_VENTA = dr["ALMACEN_VENTA"].ToString(),
                        TIPO_MOVIMIENTO = dr["TIPO_MOVIMIENTO"].ToString(),
                        TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString(),
                        NRO_DOCUMENTO = dr["NRO_DOCUMENTO"].ToString(),
                        COD_ITEM_2 = dr["COD_ITEM_2"].ToString(),
                        PROVEEDOR = dr["PROVEEDOR"]?.ToString(),
                        ALMACEN_DESTINO = dr["ALMACEN_DESTINO"]?.ToString(),
                        CANTIDAD = dr["CANTIDAD"] != DBNull.Value ? Convert.ToInt32(dr["CANTIDAD"]) : (int?)null,
                        DOC_REF_1 = dr["DOC_REF_1"]?.ToString(),
                        DOC_REF_2 = dr["DOC_REF_2"]?.ToString(),
                        DOC_REF_3 = dr["DOC_REF_3"]?.ToString(),
                        DOC_REF_4 = dr["DOC_REF_4"]?.ToString(),
                        DOC_REF_5 = dr["DOC_REF_5"]?.ToString(),
                        FECHA_TRANSACCION = dr["FECHA_TRANSACCION"] != DBNull.Value ? Convert.ToDateTime(dr["FECHA_TRANSACCION"]) : (DateTime?)null
                    });
                }
            }
            return lista;
        }

        public bool Insertar(MovInventario e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Insertar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SetParameters(cmd, e);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(MovInventario e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Actualizar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SetParameters(cmd, e);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(string codCia, string ciaVenta, string almacen, string tipoMov, string tipoDoc, string nroDoc, string codItem)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Eliminar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@COD_CIA", codCia);
                cmd.Parameters.AddWithValue("@COMPANIA_VENTA_3", ciaVenta);
                cmd.Parameters.AddWithValue("@ALMACEN_VENTA", almacen);
                cmd.Parameters.AddWithValue("@TIPO_MOVIMIENTO", tipoMov);
                cmd.Parameters.AddWithValue("@TIPO_DOCUMENTO", tipoDoc);
                cmd.Parameters.AddWithValue("@NRO_DOCUMENTO", nroDoc);
                cmd.Parameters.AddWithValue("@COD_ITEM_2", codItem);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void SetParameters(SqlCommand cmd, MovInventario e)
        {
            cmd.Parameters.AddWithValue("@COD_CIA", e.COD_CIA);
            cmd.Parameters.AddWithValue("@COMPANIA_VENTA_3", e.COMPANIA_VENTA_3);
            cmd.Parameters.AddWithValue("@ALMACEN_VENTA", e.ALMACEN_VENTA);
            cmd.Parameters.AddWithValue("@TIPO_MOVIMIENTO", e.TIPO_MOVIMIENTO);
            cmd.Parameters.AddWithValue("@TIPO_DOCUMENTO", e.TIPO_DOCUMENTO);
            cmd.Parameters.AddWithValue("@NRO_DOCUMENTO", e.NRO_DOCUMENTO);
            cmd.Parameters.AddWithValue("@COD_ITEM_2", e.COD_ITEM_2);
            cmd.Parameters.AddWithValue("@PROVEEDOR", (object)e.PROVEEDOR ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ALMACEN_DESTINO", (object)e.ALMACEN_DESTINO ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CANTIDAD", (object)e.CANTIDAD ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOC_REF_1", (object)e.DOC_REF_1 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOC_REF_2", (object)e.DOC_REF_2 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOC_REF_3", (object)e.DOC_REF_3 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOC_REF_4", (object)e.DOC_REF_4 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOC_REF_5", (object)e.DOC_REF_5 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FECHA_TRANSACCION", (object)e.FECHA_TRANSACCION ?? DBNull.Value);
        }
    }
}
