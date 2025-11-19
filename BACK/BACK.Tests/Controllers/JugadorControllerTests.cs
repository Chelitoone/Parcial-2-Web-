using Microsoft.AspNetCore.Mvc;
using Moq;
using BACK.Controllers;
using BACK.Models;
using BACK.Services;

namespace BACK.Tests.Controllers
{
    public class JugadorControllerTests
    {
        // Test 1: Verificar que el controlador se crea correctamente
        [Fact]
        public void Test1_JugadorControllerExiste()
        {
            // ARRANGE: Preparamos el servicio simulado
            var mockService = new Mock<IJugadorService>();

            // ACT: Creamos el controlador
            var controller = new JugadorController(mockService.Object);

            // ASSERT: Verificamos que no sea null
            Assert.NotNull(controller);
        }

        // Test 2: Verificar que GetJugadores devuelve OK
        [Fact]
        public async Task GetJugadores_DevuelveOK_CuandoHayJugadores()
        {
            // ARRANGE
            var mockService = new Mock<IJugadorService>();
            var controller = new JugadorController(mockService.Object);

            // Creamos una lista FALSA de jugadores para la prueba
            var jugadoresFalsos = new List<Jugador>
            {
                new Jugador { Id = 1, Nombre = "Lionel Messi", Posicion = "Delantero", Edad = 36 },
                new Jugador { Id = 2, Nombre = "Sergio Ramos", Posicion = "Defensa", Edad = 37 }
            };

            // Configuramos el servicio simulado para que devuelva nuestra lista falsa
            mockService.Setup(s => s.GetAllJugadoresAsync())
                      .ReturnsAsync(jugadoresFalsos);

            // ACT: Llamamos al método real del controlador
            var resultado = await controller.GetJugadores();

            // ASSERT: Verificamos que devuelve status 200 OK
            var okResult = resultado.Result as OkObjectResult;
            Assert.NotNull(okResult);
            Assert.Equal(200, okResult.StatusCode);

            // Verificamos que devuelve exactamente 2 jugadores
            var jugadoresDevueltos = okResult.Value as IEnumerable<Jugador>;
            Assert.Equal(2, jugadoresDevueltos.Count());
        }

        // Test 3: Verificar que GetJugador con ID inválido devuelve NotFound
        [Fact]
        public async Task GetJugador_ConIdInvalido_DevuelveNotFound()
        {
            // ARRANGE
            var mockService = new Mock<IJugadorService>();
            var controller = new JugadorController(mockService.Object);

            // Configuramos el servicio para devolver NULL (jugador no encontrado)
            mockService.Setup(s => s.GetJugadorByIdAsync(999))
                      .ReturnsAsync((Jugador)null);

            // ACT: Intentamos buscar un jugador que no existe
            var resultado = await controller.GetJugador(999);

            // ASSERT: Debe devolver 404 Not Found
            var notFoundResult = resultado.Result as NotFoundObjectResult;
            Assert.NotNull(notFoundResult);
            Assert.Equal(404, notFoundResult.StatusCode);
        }
    }
}