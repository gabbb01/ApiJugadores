using WebApiJugadores.Entities;

namespace WebApiJugadores.Features.Jugadores
{
    public class JugadoresDomainService
    {
        public JugadoresDomainService() { }

        public bool GuardarJugador(Jugador jugador)
        {
            if (string.IsNullOrEmpty(jugador.Nombre) ||
                string.IsNullOrEmpty(jugador.Apellido))
            {
                return false;
            }

            return true;
        }
    }
}
