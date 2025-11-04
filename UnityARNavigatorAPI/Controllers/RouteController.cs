using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnityARNavigatorAPI.Services;
using UnityARNavigatorAPI.Models;


namespace UnityARNavigatorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _routeService;

        // 생성자 주입을 통해 RouteService를 받아옵니다.
        public RouteController(IRouteService routeService)
        {
            _routeService = routeService;
        }

        // GET 요청 처리
        [HttpGet]
        public IActionResult GetRoute([FromQuery] double startLat, [FromQuery] double startLng, [FromQuery] double endLat, [FromQuery] double endLng)
        {
            var startPoint = new Point { lat = startLat, lng = startLng };
            var endPoint = new Point { lat = endLat, lng = endLng };

            // 경로를 찾음
            var path = _routeService.FindOptimalPath(startPoint, endPoint);

            // 경로가 없으면
            if (path == null || path.Count == 0)
            {
                return NotFound("경로를 찾을 수 없습니다");
            }

            // 정상 응답 200 Ok로 경로를 반환
            return Ok(new { Nodes = path });
        }
    }
}