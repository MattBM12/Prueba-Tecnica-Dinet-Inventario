using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Dinet.BLL;
using Dinet.Entidades;

namespace Dinet.Web.Controllers
{
    public class MovimientoController : Controller
    {
        private MovInventarioBLL bll = new MovInventarioBLL();

        public ActionResult Index()
        {
            ViewBag.FechaActual = ObtenerFechaPeru().ToString("yyyy-MM-dd");
            return View();
        }

        [HttpPost]
        public JsonResult Listar(DateTime? start, DateTime? end, string tipo, string nroDoc)
        {
            try
            {
                var lista = bll.Listar(start, end, tipo, nroDoc);
                return Json(new { success = true, data = lista });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Guardar(MovInventario model, bool esNuevo)
        {
            try
            {
                bool result;
                if (esNuevo)
                {
                    result = bll.Insertar(model);
                }
                else
                {
                    result = bll.Actualizar(model);
                }

                return Json(new { success = result, message = result ? "Operación exitosa" : "Error al procesar la solicitud" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Eliminar(string codCia, string ciaVenta, string almacen, string tipoMov, string tipoDoc, string nroDoc, string codItem)
        {
            try
            {
                bool result = bll.Eliminar(codCia, ciaVenta, almacen, tipoMov, tipoDoc, nroDoc, codItem);
                return Json(new { success = result, message = result ? "Eliminado correctamente" : "No se pudo eliminar" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private DateTime ObtenerFechaPeru()
        {
            DateTime utcNow = DateTime.UtcNow;
            TimeZoneInfo peruZone = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(utcNow, peruZone);
        }
    }
}
