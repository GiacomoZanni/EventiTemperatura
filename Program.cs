namespace EventiTemperatura
{
    public delegate void RaffreddamentoHandler(double temperatura);

    public class CSensoreTemperatura
    {
        public event RaffreddamentoHandler TemperaturaAlta;

        private double _temperatura;
        private const double _soglia = 30.0;

        public CSensoreTemperatura(double Temperatura)
        {
            _temperatura = Temperatura;
        }

        public void ControllaTemperatura()
        {
            if (_temperatura > _soglia)
            {
                TemperaturaAlta?.Invoke(_temperatura);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ===== BENVENUTO ===== ");
            Console.WriteLine("Dimmi che temperatura vuoi inserire");
            double input = double.Parse(Console.ReadLine());
            CSensoreTemperatura sensore = new CSensoreTemperatura(input);
            sensore.TemperaturaAlta += QuandoTemperaturaAlta;
            sensore.ControllaTemperatura();
        }

        static void QuandoTemperaturaAlta(double temperatura)
        {
            Console.WriteLine("Accensione Clima");
        }
    }
}