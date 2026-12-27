using funcionarios_api.Dtos;
using funcionarios_api.Mensagens;
using funcionarios_api.Repositótios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace funcionarios_api.Metodos_Extensao
{
    public static class ControllerMetodos
    {
        public static IActionResult Retornos<T>(this ControllerBase controller, Resposta<T> resposta) where T : class
        {
            if (resposta.Catch || resposta.Dados == null && resposta.Pesquisa == false)
            {
                return controller.StatusCode(500, resposta);
            }
            else if (resposta.Pesquisa)
            {
                return controller.NotFound(resposta);
            }
            else
            {
                return controller.Ok(resposta);
            }
        }
    }
}
