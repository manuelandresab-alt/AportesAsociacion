using System.Globalization;

internal struct RegistroAporte
{
    public int Mes { get; set; }
    public decimal Valor { get; set; }
    public char CodigoEstado { get; set; }
    public bool AlDia { get; set; }
}

internal sealed class Empleado
{
    private string _cedula = string.Empty;
    private string _nombres = string.Empty;
    private string _cargo = string.Empty;
    private char _estadoGeneral = 'A';

    public string Cedula
    {
        get => _cedula;
        set
        {
            if (value is null || value.Length != 10)
            {
                throw new ArgumentException("La cédula debe tener exactamente 10 dígitos.");
            }

            foreach (char caracter in value)
            {
                if (caracter < '0' || caracter > '9')
                {
                    throw new ArgumentException("La cédula debe contener solo dígitos numéricos.");
                }
            }

            _cedula = value;
        }
    }

    public string Nombres
    {
        get => _nombres;
        set => _nombres = ValidarTexto(value, nameof(Nombres));
    }

    public string Cargo
    {
        get => _cargo;
        set => _cargo = ValidarTexto(value, nameof(Cargo));
    }

    public char EstadoGeneral
    {
        get => _estadoGeneral;
        set
        {
            char estado = char.ToUpperInvariant(value);
            if (estado != 'A' && estado != 'P')
            {
                throw new ArgumentException("El estado debe ser 'A' (Al día) o 'P' (Pendiente).");
            }

            _estadoGeneral = estado;
        }
    }

    public bool AlDia { get; set; } = true;

    private static string ValidarTexto(string? valor, string nombrePropiedad)
    {
        string texto = valor?.Trim() ?? string.Empty;
        if (texto.Length == 0)
        {
            throw new ArgumentException($"{nombrePropiedad} no puede estar vacío.");
        }

        return texto;
    }
}

internal sealed class GestorAsociacion
{
    private const int CapacidadEmpleados = 30;
    private const int CantidadMeses = 12;

    private static readonly Empleado[] _empleados = new Empleado[CapacidadEmpleados];
    private static readonly string[] _nombresMeses =
    {
        "Ene", "Feb", "Mar", "Abr", "May", "Jun",
        "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"
    };
    private static readonly decimal[,] _matrizMontos = new decimal[CapacidadEmpleados, CantidadMeses];
    private static readonly RegistroAporte[,] _matrizRegistros =
        new RegistroAporte[CapacidadEmpleados, CantidadMeses];
    private static int _cantidadEmpleados;

    static GestorAsociacion()
    {
        PrecargarDatosEjemplo();
    }

    public int CantidadEmpleados => _cantidadEmpleados;

    public void RegistrarNuevoEmpleado(string cedula, string nombres, string cargo, int mes, decimal valor, char estado)
    {
        ValidarMesYValor(mes, valor);
        char estadoValidado = NormalizarEstado(estado);
        if (_cantidadEmpleados >= CapacidadEmpleados)
        {
            throw new InvalidOperationException("Se alcanzó la capacidad máxima de 30 empleados.");
        }

        if (BuscarIndicePorCedula(cedula) >= 0)
        {
            throw new ArgumentException("Ya existe un empleado con esa cédula.");
        }

        var empleado = new Empleado
        {
            Cedula = cedula,
            Nombres = nombres,
            Cargo = cargo
        };
        int indice = _cantidadEmpleados;
        _empleados[indice] = empleado;
        _cantidadEmpleados++;
        RegistrarAporte(indice, mes, valor, estadoValidado);
    }

    public void RegistrarAporteExistente(string cedula, int mes, decimal valor, char estado)
    {
        int indice = BuscarIndicePorCedula(cedula);
        if (indice < 0)
        {
            throw new ArgumentException("No se encontró un empleado con esa cédula.");
        }

        RegistrarAporte(indice, mes, valor, estado);
    }

    public void VisualizarIntegrantes()
    {
        if (_cantidadEmpleados == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        Console.WriteLine("\nINTEGRANTES DE LA ASOCIACIÓN");
        Console.WriteLine(new string('-', 90));
        Console.WriteLine("{0,-12} {1,-28} {2,-22} {3,-12} {4,12}",
            "Cédula", "Nombres", "Cargo", "Estado", "Total");
        for (int indice = 0; indice < _cantidadEmpleados; indice++)
        {
            Empleado empleado = ObtenerEmpleado(indice);
            decimal total = ObtenerTotalEmpleado(indice);
            Console.WriteLine("{0,-12} {1,-28} {2,-22} {3,-12} {4,12}",
                empleado.Cedula, Ajustar(empleado.Nombres, 28), Ajustar(empleado.Cargo, 22),
                DescribirEstado(empleado.EstadoGeneral), Formatear(total));
        }
    }

    public void ConsultarPorCedula(string cedula)
    {
        int indice = BuscarIndicePorCedula(cedula);
        if (indice < 0)
        {
            throw new ArgumentException("No se encontró un empleado con esa cédula.");
        }

        Empleado empleado = ObtenerEmpleado(indice);
        Console.WriteLine($"\nCédula: {empleado.Cedula}");
        Console.WriteLine($"Nombres: {empleado.Nombres}");
        Console.WriteLine($"Cargo: {empleado.Cargo}");
        Console.WriteLine($"Estado: {DescribirEstado(empleado.EstadoGeneral)}");
        Console.WriteLine($"Total acumulado: {Formatear(ObtenerTotalEmpleado(indice))}");
        Console.WriteLine("Aportes registrados:");
        bool tieneAportes = false;
        for (int mes = 0; mes < CantidadMeses; mes++)
        {
            RegistroAporte registro = _matrizRegistros[indice, mes];
            if (registro.Mes != 0)
            {
                tieneAportes = true;
                Console.WriteLine($"  {_nombresMeses[mes]}: {Formatear(registro.Valor)} - {DescribirEstado(registro.CodigoEstado)}");
            }
        }

        if (!tieneAportes)
        {
            Console.WriteLine("  Sin aportes registrados.");
        }
    }

    public void FiltrarPorEstado(char estado)
    {
        char estadoBuscado = NormalizarEstado(estado);
        Console.WriteLine($"\nEMPLEADOS {DescribirEstado(estadoBuscado).ToUpperInvariant()}");
        Console.WriteLine(new string('-', 72));
        bool encontrado = false;
        for (int indice = 0; indice < _cantidadEmpleados; indice++)
        {
            Empleado empleado = ObtenerEmpleado(indice);
            if (empleado.EstadoGeneral == estadoBuscado)
            {
                encontrado = true;
                Console.WriteLine($"{empleado.Cedula} | {empleado.Nombres} | {empleado.Cargo} | Total: {Formatear(ObtenerTotalEmpleado(indice))}");
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No hay empleados que coincidan con ese estado.");
        }
    }

    public void MostrarReporte()
    {
        Console.WriteLine("\nREPORTE GENERAL DE APORTES");
        Console.WriteLine("Los guiones indican meses sin aporte registrado.");

        Console.Write("{0,-25}", "Integrante");
        for (int mes = 0; mes < CantidadMeses; mes++)
        {
            Console.Write("{0,9}", _nombresMeses[mes]);
        }
        Console.WriteLine("{0,12} {1,12}", "Total", "Promedio");
        Console.WriteLine(new string('-', 25 + CantidadMeses * 9 + 24));

        decimal[] totalesMes = new decimal[CantidadMeses];
        int[] cantidadesMes = new int[CantidadMeses];
        for (int indice = 0; indice < _cantidadEmpleados; indice++)
        {
            Empleado empleado = ObtenerEmpleado(indice);
            Console.Write("{0,-25}", Ajustar(empleado.Nombres, 25));
            decimal totalEmpleado = 0m;
            int mesesConAporte = 0;
            for (int mes = 0; mes < CantidadMeses; mes++)
            {
                RegistroAporte registro = _matrizRegistros[indice, mes];
                if (registro.Mes == 0)
                {
                    Console.Write("{0,9}", "-");
                    continue;
                }

                Console.Write("{0,9}", Formatear(registro.Valor));
                totalEmpleado += registro.Valor;
                mesesConAporte++;
                totalesMes[mes] += registro.Valor;
                cantidadesMes[mes]++;
            }

            double promedioEmpleado = mesesConAporte == 0
                ? 0d
                : (double)totalEmpleado / mesesConAporte;
            Console.WriteLine("{0,12} {1,12}", Formatear(totalEmpleado), Formatear(promedioEmpleado));
        }

        Console.WriteLine(new string('-', 25 + CantidadMeses * 9 + 24));
        Console.Write("{0,-25}", "Total por mes");
        for (int mes = 0; mes < CantidadMeses; mes++)
        {
            Console.Write("{0,9}", Formatear(totalesMes[mes]));
        }
        Console.WriteLine();

        Console.Write("{0,-25}", "Promedio por mes");
        for (int mes = 0; mes < CantidadMeses; mes++)
        {
            double promedioMes = cantidadesMes[mes] == 0
                ? 0d
                : (double)totalesMes[mes] / cantidadesMes[mes];
            Console.Write("{0,9}", Formatear(promedioMes));
        }
        Console.WriteLine();
    }

    private static void RegistrarAporte(int indiceEmpleado, int mes, decimal valor, char estado)
    {
        ValidarMesYValor(mes, valor);
        char estadoValidado = NormalizarEstado(estado);
        int indiceMes = mes - 1;
        if (_matrizRegistros[indiceEmpleado, indiceMes].Mes != 0)
        {
            throw new InvalidOperationException($"Ya existe un aporte registrado para {_nombresMeses[indiceMes]}.");
        }

        bool alDia = estadoValidado == 'A';
        _matrizMontos[indiceEmpleado, indiceMes] = valor;
        _matrizRegistros[indiceEmpleado, indiceMes] = new RegistroAporte
        {
            Mes = mes,
            Valor = valor,
            CodigoEstado = estadoValidado,
            AlDia = alDia
        };
        ActualizarEstadoGeneral(indiceEmpleado);
    }

    private static void ActualizarEstadoGeneral(int indiceEmpleado)
    {
        bool tienePendiente = false;
        for (int mes = 0; mes < CantidadMeses; mes++)
        {
            RegistroAporte registro = _matrizRegistros[indiceEmpleado, mes];
            if (registro.Mes != 0 && !registro.AlDia)
            {
                tienePendiente = true;
                break;
            }
        }

        Empleado empleado = ObtenerEmpleado(indiceEmpleado);
        empleado.EstadoGeneral = tienePendiente ? 'P' : 'A';
        empleado.AlDia = !tienePendiente;
    }

    private static void PrecargarDatosEjemplo()
    {
        CrearEmpleadoPrecargado("0102030405", "Ana Lucía Pérez", "Contadora", 'A',
            new decimal[] { 25m, 25m, 25m });
        CrearEmpleadoPrecargado("0912345678", "Carlos Mena", "Secretario", 'P',
            new decimal[] { 25m, 25m, 25m });
        CrearEmpleadoPrecargado("1709876543", "María José Ruiz", "Tesorera", 'A',
            new decimal[] { 30m, 30m, 30m });
    }

    private static void CrearEmpleadoPrecargado(string cedula, string nombres, string cargo, char estado,
        decimal[] valoresPorMes)
    {
        int indice = _cantidadEmpleados;
        var empleado = new Empleado
        {
            Cedula = cedula,
            Nombres = nombres,
            Cargo = cargo,
            EstadoGeneral = estado,
            AlDia = estado == 'A'
        };
        _empleados[indice] = empleado;
        _cantidadEmpleados++;

        for (int mes = 0; mes < valoresPorMes.Length; mes++)
        {
            if (valoresPorMes[mes] > 0m)
            {
                RegistrarAporte(indice, mes + 1, valoresPorMes[mes], estado);
            }
        }
    }

    private static void ValidarMesYValor(int mes, decimal valor)
    {
        if (mes < 1 || mes > CantidadMeses)
        {
            throw new ArgumentOutOfRangeException(nameof(mes), "El mes debe estar entre 1 y 12.");
        }
        if (valor <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(valor), "El valor del aporte debe ser mayor que cero.");
        }
    }

    private static char NormalizarEstado(char estado)
    {
        char estadoNormalizado = char.ToUpperInvariant(estado);
        if (estadoNormalizado != 'A' && estadoNormalizado != 'P')
        {
            throw new ArgumentException("El estado debe ser 'A' (Al día) o 'P' (Pendiente).");
        }

        return estadoNormalizado;
    }

    private static int BuscarIndicePorCedula(string cedula)
    {
        for (int indice = 0; indice < _cantidadEmpleados; indice++)
        {
            if (ObtenerEmpleado(indice).Cedula == cedula)
            {
                return indice;
            }
        }

        return -1;
    }

    private static Empleado ObtenerEmpleado(int indice)
    {
        return _empleados[indice]
            ?? throw new InvalidOperationException("No existe un empleado en la posición solicitada.");
    }

    private static decimal ObtenerTotalEmpleado(int indice)
    {
        decimal total = 0m;
        for (int mes = 0; mes < CantidadMeses; mes++)
        {
            total += _matrizMontos[indice, mes];
        }

        return total;
    }

    private static string DescribirEstado(char estado) => estado == 'A' ? "Al día" : "Pendiente";
    private static string Formatear(decimal valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);
    private static string Formatear(double valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Ajustar(string texto, int ancho)
    {
        return texto.Length <= ancho ? texto : texto[..(ancho - 3)] + "...";
    }
}

internal static class Program
{
    private static readonly GestorAsociacion _gestor = new();

    private static void Main()
    {
        Console.WriteLine("SISTEMA DE APORTES DE UNA ASOCIACIÓN DE EMPLEADOS");
        bool continuar = true;
        while (continuar)
        {
            try
            {
                MostrarMenu();
                int opcion = LeerEntero("Seleccione una opción: ");
                switch (opcion)
                {
                    case 1:
                        MenuRegistrar();
                        break;
                    case 2:
                        _gestor.VisualizarIntegrantes();
                        break;
                    case 3:
                        MenuConsultar();
                        break;
                    case 4:
                        _gestor.MostrarReporte();
                        break;
                    case 5:
                        continuar = false;
                        Console.WriteLine("Gracias por utilizar el sistema.");
                        break;
                    default:
                        Console.WriteLine("Opción fuera de rango. Seleccione del 1 al 5.");
                        break;
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Formato inválido: {ex.Message}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Valor fuera de rango: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Dato inválido: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"No se pudo completar la operación: {ex.Message}");
                continuar = false;
            }

            if (continuar)
            {
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }
        }
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("\nMENÚ PRINCIPAL");
        Console.WriteLine("1. Registrar");
        Console.WriteLine("2. Visualizar integrantes");
        Console.WriteLine("3. Consultar por criterio");
        Console.WriteLine("4. Mostrar reporte de resumen");
        Console.WriteLine("5. Salir");
    }

    private static void MenuRegistrar()
    {
        Console.WriteLine("\nREGISTRAR");
        Console.WriteLine("1. Nuevo empleado con su aporte");
        Console.WriteLine("2. Nuevo aporte a un empleado existente");
        int opcion = LeerEntero("Seleccione una opción: ");
        switch (opcion)
        {
            case 1:
                RegistrarNuevoEmpleado();
                break;
            case 2:
                RegistrarAporteExistente();
                break;
            default:
                Console.WriteLine("Opción de registro inválida.");
                break;
        }
    }

    private static void MenuConsultar()
    {
        Console.WriteLine("\nCONSULTAR");
        Console.WriteLine("1. Buscar por cédula");
        Console.WriteLine("2. Filtrar por estado (A/P)");
        int opcion = LeerEntero("Seleccione una opción: ");
        switch (opcion)
        {
            case 1:
                _gestor.ConsultarPorCedula(LeerCedula());
                break;
            case 2:
                _gestor.FiltrarPorEstado(LeerEstado());
                break;
            default:
                Console.WriteLine("Opción de consulta inválida.");
                break;
        }
    }

    private static void RegistrarNuevoEmpleado()
    {
        string cedula = LeerCedula();
        string nombres = LeerTexto("Nombres: ");
        string cargo = LeerTexto("Cargo: ");
        int mes = LeerMes();
        decimal valor = LeerValor();
        char estado = LeerEstado();
        _gestor.RegistrarNuevoEmpleado(cedula, nombres, cargo, mes, valor, estado);
        Console.WriteLine("Empleado y aporte registrados correctamente.");
    }

    private static void RegistrarAporteExistente()
    {
        string cedula = LeerCedula();
        int mes = LeerMes();
        decimal valor = LeerValor();
        char estado = LeerEstado();
        _gestor.RegistrarAporteExistente(cedula, mes, valor, estado);
        Console.WriteLine("Aporte registrado correctamente.");
    }

    private static int LeerEntero(string mensaje)
    {
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                string entrada = LeerEntrada();
                return int.Parse(entrada, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                Console.WriteLine("Ingrese un número entero válido.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("El número ingresado está fuera del rango permitido.");
            }
        }
    }

    private static string LeerCedula()
    {
        while (true)
        {
            try
            {
                Console.Write("Cédula (10 dígitos): ");
                string cedula = LeerEntrada().Trim();
                _ = new Empleado { Cedula = cedula, Nombres = "Validación", Cargo = "Validación" };
                return cedula;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static string LeerTexto(string mensaje)
    {
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                string texto = LeerEntrada().Trim();
                if (string.IsNullOrWhiteSpace(texto))
                {
                    throw new ArgumentException("El valor no puede estar vacío.");
                }

                return texto;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static int LeerMes()
    {
        while (true)
        {
            try
            {
                int mes = LeerEntero("Mes del aporte (1-12): ");
                if (mes < 1 || mes > 12)
                {
                    throw new ArgumentOutOfRangeException(nameof(mes), "El mes debe estar entre 1 y 12.");
                }

                return mes;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static decimal LeerValor()
    {
        while (true)
        {
            Console.Write("Valor del aporte (use punto decimal, por ejemplo 25.50): ");
            string entrada = LeerEntrada();
            if (!decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
            {
                Console.WriteLine("Ingrese un valor decimal válido usando el punto como separador decimal.");
                continue;
            }

            if (valor <= 0m)
            {
                Console.WriteLine("El valor del aporte debe ser mayor que cero.");
                continue;
            }

            return valor;
        }
    }

    private static char LeerEstado()
    {
        while (true)
        {
            try
            {
                Console.Write("Estado del aporte (A = Al día, P = Pendiente): ");
                string entrada = LeerEntrada().Trim();
                if (entrada.Length != 1)
                {
                    throw new FormatException("Ingrese solamente A o P.");
                }

                char estado = char.ToUpperInvariant(entrada[0]);
                if (estado != 'A' && estado != 'P')
                {
                    throw new ArgumentException("El estado debe ser A o P.");
                }

                return estado;
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static string LeerEntrada()
    {
        return Console.ReadLine()
            ?? throw new InvalidOperationException("No se recibió entrada. El programa finalizará.");
    }
}
