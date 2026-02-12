    namespace AppPark.Services
    {
        public interface ISunmiPrinterService
        {
            void Init();
            void PrintEntrada(string placa, int ticket, DateTime fechaEntrada);
        }
    }




