using System;

namespace SalonDeBelleza
{

    public abstract class DataSalon
    {
        
    }

    public class CLIENTE
    {
       public string idcliente {  get; set; }
        public string nombre_cliente { get; set; }
        public string apellido_cleint { get; set; }
        public string telefono_cliente { get; set; }
        public string direccion_cliente { get; set; }

    }

    public class SERVICIO
    {
        public string idservicio { get; set; }
        public string nombre_servicio { get; set; }
        public string descripciont { get; set; }
        public string precio { get; set; }
        
    }

    public class CITA
    {
        public string idcita { get; set; }
        public string idcliente { get; set; }
        public string idservicio { get; set; }
        public string idempleado { get; set; }
        public string fecha_cita { get; set; }
        public string hora_cita { get; set; }


    }



    public class EMPLEADO
    {
        public string idempleado { get; set; }
        public string nombre_empleado { get; set; }
        public string apellido_empleado { get; set; }
        public string telefono_empleadoe { get; set; }
        public string direccion_empleado { get; set; }
      


    }
}
