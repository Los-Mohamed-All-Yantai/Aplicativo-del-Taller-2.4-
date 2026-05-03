using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_2._4_gianfra
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from a in db.TAsistencias
                               join s in db.TSocios on a.IdSocio equals s.IdSocio
                               join sr in db.TSociosRutinas on s.IdSocio equals sr.IdSocio
                               join r in db.TRutinas on sr.IdRutina equals r.IdRutina
                               join ent in db.TEntrenadores on r.IdEntrenador equals ent.IdEntrenador
                               select new
                               {
                                   Socio = s.nombre,
                                   FechaEntrada = a.fecha,
                                   RutinaActual = r.nombre,
                                   Dificultad = r.nivelDificultad,
                                   CoachAsignado = ent.nombre
                               };
                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from p in db.TPagos
                               join s in db.TSocios on p.IdSocio equals s.IdSocio
                               join sc in db.TSociosClases on s.IdSocio equals sc.IdSocio
                               join c in db.TClasesGrupales on sc.IdClase equals c.IdClase
                               join ent in db.TEntrenadores on c.IdEntrenador equals ent.IdEntrenador
                               select new
                               {
                                   Socio = s.nombre,
                                   Monto = p.monto,
                                   ClaseQueAsiste = c.nombreClase,
                                   InstructorClase = ent.nombre,
                                   FechaPago = p.fechaPago
                               };
                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void btnConsulta1_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from s in db.TSocios
                               orderby s.fechaInscripcion descending
                               select new
                               {
                                   s.nombre,
                                   s.paterno,
                                   s.fechaInscripcion
                               };

                dgvConsulta.DataSource = consulta.ToList();
            }
        }

        private void btnConsulta7_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from p in db.TPagos
                               join s in db.TSocios on p.IdSocio equals s.IdSocio
                               join sm in db.TSociosMembresias on s.IdSocio equals sm.IdSocio
                               join m in db.TMembresias on sm.IdMembresia equals m.IdMembresia
                               join sr in db.TSociosRutinas on s.IdSocio equals sr.IdSocio
                               select new
                               {
                                   NombreSocio = s.nombre,
                                   Apellidos = s.paterno + " " + s.materno,
                                   TipoPlan = m.tipoMenbresia,
                                   MontoPagado = p.monto,
                                   Metodo = p.metodoPago,
                                   FechaDePago = p.fechaPago,
                                   CoachAsignado = sr.TRutina.TEntrenadore.nombre // 5ta tabla vía navegación
                               };

                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConsulta2_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from p in db.TPagos
                               orderby p.fechaPago descending
                               select new
                               {
                                   p.IdSocio,
                                   p.monto,
                                   p.fechaPago
                               };

                dgvConsulta.DataSource = consulta.ToList();
            }
        }

        private void btnConsulta3_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from s in db.TSocios
                               join sr in db.TSociosRutinas on s.IdSocio equals sr.IdSocio
                               join r in db.TRutinas on sr.IdRutina equals r.IdRutina
                               join ent in db.TEntrenadores on r.IdEntrenador equals ent.IdEntrenador
                               join sm in db.TSociosMembresias on s.IdSocio equals sm.IdSocio
                               select new
                               {
                                   Socio = s.nombre,
                                   Rutina = r.nombre,
                                   Coach = ent.nombre,
                                   PlanMembresia = sm.TMembresia.tipoMenbresia,
                                   EstadoMembresia = sm.activo
                               };
                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void btnConsulta6_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from s in db.TSocios
                               join sm in db.TSociosMembresias on s.IdSocio equals sm.IdSocio
                               join sc in db.TSociosClases on s.IdSocio equals sc.IdSocio
                               join c in db.TClasesGrupales on sc.IdClase equals c.IdClase
                               join a in db.TAsistencias on s.IdSocio equals a.IdSocio
                               select new
                               {
                                   Socio = s.nombre,
                                   Plan = sm.TMembresia.tipoMenbresia,
                                   Clase = c.nombreClase,
                                   Instructor = c.TEntrenadore.nombre,
                                   UltimoIngreso = a.fecha
                               };
                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void btnConsulta8_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from s in db.TSocios
                               join sr in db.TSociosRutinas on s.IdSocio equals sr.IdSocio
                               join r in db.TRutinas on sr.IdRutina equals r.IdRutina
                               join sc in db.TSociosClases on s.IdSocio equals sc.IdSocio
                               join p in db.TPagos on s.IdSocio equals p.IdSocio
                               select new
                               {
                                   Socio = s.nombre,
                                   Rutina = r.nombre,
                                   Clase = sc.TClasesGrupale.nombreClase,
                                   UltimoPago = p.monto,
                                   Metodo = p.metodoPago
                               };
                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void btnConsulta9_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from c in db.TClasesGrupales
                               join ent in db.TEntrenadores on c.IdEntrenador equals ent.IdEntrenador
                               join sc in db.TSociosClases on c.IdClase equals sc.IdClase
                               join s in db.TSocios on sc.IdSocio equals s.IdSocio
                               join a in db.TAsistencias on s.IdSocio equals a.IdSocio
                               select new
                               {
                                   Clase = c.nombreClase,
                                   Instructor = ent.nombre,
                                   SocioAsistente = s.nombre,
                                   FechaMarcada = a.fecha,
                                   HoraEntrada = a.horaEntrada
                               };
                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }

        private void btnConsulta10_Click(object sender, EventArgs e)
        {
            using (BDGimnasioFitLifeEntities db = new BDGimnasioFitLifeEntities())
            {
                var consulta = from m in db.TMembresias
                               join sm in db.TSociosMembresias on m.IdMembresia equals sm.IdMembresia
                               join s in db.TSocios on sm.IdSocio equals s.IdSocio
                               join sr in db.TSociosRutinas on s.IdSocio equals sr.IdSocio
                               join r in db.TRutinas on sr.IdRutina equals r.IdRutina
                               select new
                               {
                                   NombreSocio = s.nombre,
                                   Apellidos = s.paterno + " " + s.materno,
                                   DNI = s.DNI,
                                   PlanActual = m.tipoMenbresia,
                                   PrecioPlan = m.Precio,
                                   RutinaAsignada = r.nombre,
                                   Dificultad = r.nivelDificultad,
                                   Entrenador = r.TEntrenadore.nombre // Navegación a la tabla Entrenadores
                               };

                dgvConsulta.DataSource = consulta.Distinct().ToList();
            }
        }
    }
}
