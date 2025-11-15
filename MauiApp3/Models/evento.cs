namespace MauiApp2.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public string Local { get; set; }
        public int Participantes { get; set; }
        public double CustoPorParticipante { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }

        public int DuracaoDias
        {
            get
            {
                TimeSpan duracao = DataTermino - DataInicio;
                return duracao.Days;
            }
        }

        public double CustoTotal
        {
            get
            {
                return Participantes * CustoPorParticipante;
            }
        }
    }
}