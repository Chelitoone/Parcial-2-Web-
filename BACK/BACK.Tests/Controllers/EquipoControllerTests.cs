using Microsoft.AspNetCore.Mvc;
using Moq;
using BACK.Controllers;
using BACK.Models;
using BACK.Services;

namespace BACK.Tests.Controllers
{
    public class EquipoControllerTests
    {
       
        [Fact]
        public void Test1_EquipoControllerExiste()
        {
            // ARRANGE (Preparar)
            // Crea un servicio simulado
            var mockService = new Mock<IEquipoService>();

            // ACT (Actuar)
            // Crea el controlador real
            var controller = new EquipoController(mockService.Object);

            // ASSERT (Verificar)
            // Simplemente verificamos que el controlador se creó correctamente
            Assert.NotNull(controller); // Esto debe ser verdadero
        }

       
        [Fact]
        public async Task GetEquipos_DevuelveListaVacia_CuandoNoHayEquipos()
        {
            // ARRANGE
            var mockService = new Mock<IEquipoService>();
            var controller = new EquipoController(mockService.Object);

            // Configuramos el servicio para devolver una lista vacía
            mockService.Setup(s => s.GetAllEquiposAsync())
                      .ReturnsAsync(new List<Equipo>()); // Lista vacía

            // ACT
            var resultado = await controller.GetEquipos();

            // ASSERT
            // Verificamos que el resultado es del tipo OkObjectResult
            var okResult = resultado.Result as OkObjectResult;
            Assert.NotNull(okResult); // No debe ser null

            // Verificamos que el código de status es 200 (OK)
            Assert.Equal(200, okResult.StatusCode);
        }
    }
}