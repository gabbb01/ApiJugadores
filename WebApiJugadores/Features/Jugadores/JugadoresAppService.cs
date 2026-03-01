using WebApiJugadores.Entities;

namespace WebApiJugadores.Features.Jugadores
{
    public class JugadoresAppService
    {
        private List<Jugador> jugadores = new List<Jugador>();
        private JugadoresDomainService domain;
        public JugadoresAppService()
        {
            Jugador jugador1 = new Jugador();
            jugador1.Id = 1;
            jugador1.Nombre = "Leo";
            jugador1.Apellido = "Messi";
            jugador1.Posicion = "Extremo izquierdo";
            jugador1.NumeroCamisa = 10;
            jugadores.Add(jugador1);


            Jugador jugador2 = new Jugador();
            jugador2.Id = 2;
            jugador2.Nombre = "Pedro";
            jugador2.Apellido = "Gonzalez";
            jugador2.Posicion = "Mediocampista";
            jugador2.NumeroCamisa = 8;
            jugadores.Add(jugador2);


            Jugador jugador3 = new Jugador();
            jugador3.Id = 3;
            jugador3.Nombre = "Alejandro";
            jugador3.Apellido = "Balde";
            jugador3.Posicion = "Lateral izquierdo";
            jugador3.NumeroCamisa = 3;
            jugadores.Add(jugador3);


            Jugador jugador4 = new Jugador();
            jugador4.Id = 4;
            jugador4.Nombre = "Eric";
            jugador4.Apellido = "Garcia";
            jugador4.Posicion = "Defensa central";
            jugador4.NumeroCamisa = 24;
            jugadores.Add(jugador4);


            Jugador jugador5 = new Jugador();
            jugador5.Id = 5;
            jugador5.Nombre = "Fermin";
            jugador5.Apellido = "Lopez";
            jugador5.Posicion = "Mediocampista";
            jugador5.NumeroCamisa = 16;
            jugadores.Add(jugador5);

            domain = new JugadoresDomainService();
        }

        public List<Jugador> ObtenerJugadores()
        {
            return jugadores; 
        }

        public Jugador ObtenerJugadorId(int Id)
        {
            return jugadores.Where(x => x.Id == Id).First();
        }

        public void GuadarJugador(Jugador jugador)
        {
            if (!domain.GuardarJugador(jugador))
            {
                return;
            }
            jugadores.Add(jugador);
        }

        public void ActualizarJugador(Jugador jugador)
        {
            Jugador? jugadorExistente =
                jugadores.Where(x => x.Id == jugador.Id).FirstOrDefault();

            if (jugadorExistente == null)
            {
                return;
            }
            jugadorExistente.Nombre = jugador.Nombre;
            jugadorExistente.Apellido = jugador.Apellido;
            jugadorExistente.Posicion = jugador.Posicion;
            jugadorExistente.NumeroCamisa = jugador.NumeroCamisa;
        }

        public void EliminarJugador(int id)
        {
            jugadores.RemoveAll(x => x.Id == id);
        }

    }
}
