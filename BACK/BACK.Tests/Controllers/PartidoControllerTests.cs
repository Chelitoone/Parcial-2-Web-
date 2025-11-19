using Microsoft.AspNetCore.Mvc;
using Moq;
using BACK.Controllers;
using BACK.Models;
using BACK.Services;

namespace BACK.Tests.Controllers
{
    public class PartidoControllerTests
    {
        // Test 1: Verificar que el controlador se crea correctamente
        [Fact]
        public void Test1_PartidoControllerExiste()
        {
            // ARRANGE
            var mockService = new Mock<IPartidoService>();

            // ACT
            var controller = new PartidoController(mockService.Object);

            // ASSERT
            Assert.NotNull(controller);
        }

        // Test 2: Verificar que GetPartidos funciona
        [Fact]
        public async Task GetPartidos_DevuelveOK_CuandoHayPartidos()
        {
            // ARRANGE
            var mockService = new Mock<IPartidoService>();
            var controller = new PartidoController(mockService.Object);

            // Creamos partidos FALSOS para la prueba
            var partidosFalsos = new List<Partido>
            {
                new Partido { Id = 1, Fecha = DateTime.Now, GolesLocal = 2, GolesVisitante = 1 },
                new Partido { Id = 2, Fecha = DateTime.Now.AddDays(-1), GolesLocal = 0, GolesVisitante = 3 }
            };

            mockService.Setup(s => s.GetAllPartidosAsync())
                      .ReturnsAsync(partidosFalsos);

            // ACT
            var resultado = await controller.GetPartidos();

            // ASSERT
            var okResult = resultado.Result as OkObjectResult;
            Assert.NotNull(okResult);
            Assert.Equal(200, okResult.StatusCode);
        }

        // Test 3: Verificar que DELETE funciona correctamente
        [Fact]
        public async Task DeletePartido_ConIdValido_DevuelveNoContent()
        {
            // ARRANGE
            var mockService = new Mock<IPartidoService>();
            var controller = new PartidoController(mockService.Object);

            // Configuramos el servicio para devolver TRUE (eliminación exitosa)
            mockService.Setup(s => s.DeletePartidoAsync(1))
                      .ReturnsAsync(true);

            // ACT: Intentamos eliminar un partido
            var resultado = await controller.DeletePartido(1);

            // ASSERT: Debe devolver 204 No Content (eliminación exitosa)
            var noContentResult = resultado as NoContentResult;
            Assert.NotNull(noContentResult);
            Assert.Equal(204, noContentResult.StatusCode);
        }
    }
}