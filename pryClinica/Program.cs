using System.Numerics;

namespace pryClinica
{
    internal class Program
    {
        /*
          Una clinica realiza el registro de 10 consultas y a continuación se enlistan;
        
        1.- Juan Peres
        2.- Ana Lopes
        3.- Carlos Ruiz
        4.- Maria Torres
        5.- Jose Diaz
        6.- Laura Mendoza
        7.- Pedro Rojas
        8.- Sofia Castro
        9.- Luis Martines
        10.- Daniela Gomez

        Por cada consulta se debe indivar el tipo de atencion:
        1.- Consulta general costo 50 pesos
        especializada 100
        consulta de urgencia 200

        al finalzar se debe generar el siguiente reporte:

        1.- Cantidad de consultas generales
        2.- Cantidad de consultas especializadaas
        3.- Cantidad de consultas urgencia
        4.- total de dinero recaudado en consulta general
        5.- total de dinero recaudado en consulta especializadas
        6.- total de dinero recaudado en consulta urgencias
        7.- total por los 3 tpos de consulta
        8.- lista de pacientes atendidos de urgencia

        */
        static void Main(string[] args)
        {
            string nombrePaciente = "";
            int opcConsulta;
            double dineroTotal;
            //contadores
            int contConsultaGenerales = 0;
            int contConsultaEspecializada = 0;
            int contConsultaUrgente = 0;
            //acumuladores de dinero
            double acumDineroGeneral = 0;
            double acumDineroEspecializado = 0;
            double acumDineroUrgencias = 0;
            //acumuladpres de pacientes
            string acumListaPUrgencia = "";

            Console.WriteLine("==================================================");
            for (int i = 1; i <= 10; i++)
            {//inicia for
                switch (i)
                {
                    case 1:
                        nombrePaciente = "Juan Peres";
                        break;
                    case 2:
                        nombrePaciente = "Ana Lopes";
                        break;
                    case 3:
                        nombrePaciente = "Carlos Ruiz";
                        break;
                    case 4:
                        nombrePaciente = "Maria Torres";
                        break;
                    case 5:
                        nombrePaciente = "Jose Diaz";
                        break;
                    case 6:
                        nombrePaciente = "Laura Mendoza";
                        break;
                    case 7:
                        nombrePaciente = "Pedro Rojas";
                        break;
                    case 8:
                        nombrePaciente = "Sofia Castro";
                        break;
                    case 9:
                        nombrePaciente = "Luis Martines";
                        break;
                    case 10:
                        nombrePaciente = "Daniela Gomez";
                        break;
                }
                Console.WriteLine($"TIPO DE CONSULTA DEL PACIENTE {nombrePaciente}:");
                Console.WriteLine("1.- Consulta general: costo 50 pesos");
                Console.WriteLine("2.- Consulta especializada: costo 100 pesos");
                Console.WriteLine("3.- Consulta de Urgencia: costo 200 pesos");
                opcConsulta = int.Parse(Console.ReadLine());
                switch (opcConsulta)
                {
                    case 1:
                        contConsultaGenerales++;
                        acumDineroGeneral += 50;
                        break;
                    case 2:
                        contConsultaEspecializada++;
                        acumDineroEspecializado += 100;
                        break;
                    case 3:
                        contConsultaUrgente++;
                        acumDineroUrgencias += 200;
                        acumListaPUrgencia += nombrePaciente + "\n";
                        break;
                }
            }//termina for

            dineroTotal = acumDineroGeneral + acumDineroEspecializado + acumDineroUrgencias;

            Console.WriteLine("==================================================");
            Console.WriteLine($"Cantidad de consultas generales: {contConsultaGenerales}");
            Console.WriteLine($"Cantidad de consultas especializadas: {contConsultaEspecializada}");
            Console.WriteLine($"Cantidad de consultas Urgentes: {contConsultaUrgente}");
            Console.WriteLine($"Dinero recaudado en consulta general: ${acumDineroGeneral}");
            Console.WriteLine($"Dinero recaudado en consulta especializado: ${acumDineroEspecializado}");
            Console.WriteLine($"Dinero recaudado en consulta Urgente: ${acumDineroUrgencias}");
            Console.WriteLine($"Total por los 3 tpos de consulta: ${dineroTotal}");
            Console.WriteLine("LISTA DE PACIENTES ATENDIDOS EN URGENCIAS:");
            Console.WriteLine(acumListaPUrgencia);
            Console.WriteLine("==================================================");
        }
    }
}