using System.Runtime.InteropServices;
using UnityARNavigatorAPI.Data;
using UnityARNavigatorAPI.Models;

namespace UnityARNavigatorAPI.Services
{
    public class RouteService : IRouteService
    {
        // C++ DLL의 FindPath 함수를 C#에서 사용할 수 있도록 선언
        private const string DllPath = "PathfinderCore.dll";

        [DllImport(DllPath, CallingConvention = CallingConvention.Cdecl)]
        private static extern int FindPath(
            Point startPoint,
            Point endPoint,
            [In] NativeNode[] allNodes,
            int nodeCount,
            [In] NativeEdge[] allEdges,
            int edgeCount,
            [Out] int[] outPathNodeIds,
            int maxPathSize);

        private readonly AppDbContext _dbContext;

        public RouteService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }




        public List<Node>? FindOptimalPath(Point startPoint, Point endPoint)
        {
            // DB에 모든 데이터를 조회
            var allDbNodes = _dbContext.Nodes.ToList();
            var allDbEdges = _dbContext.Edges.ToList();

            if (!allDbNodes.Any() || !allDbEdges.Any())
            {
                return null;
            }

            // DB에서 가져온 정보를 구조체로 모두 생성
            var nativeNodes = allDbNodes.Select(n => new NativeNode
            {
                id = n.Id,
                lat = n.Lat,
                lng = n.Lng
            }).ToArray();

            var nativeEdges = allDbEdges.Select(e => new NativeEdge
            {
                sourceNodeId = e.SourceNodeId,
                targetNodeId = e.TargetNodeId,
                cost = e.Cost
            }).ToArray();

            // 가져온 경로의 크기
            int maxPathSize = allDbNodes.Count;

            // 경로 크기를 바탕으로 경로 ID를 담을 동적 배열을 선언
            int[] outputPathIds = new int[maxPathSize];

            // C++ 함수를 호출하여 경로를 가져옴
            // outputPathIds를 포인터로 보내어 경로가 저장되며, pathLength는 전체 경로 크기를 반환
            int pathLength = FindPath(
                startPoint,
                endPoint,
                nativeNodes,
                nativeNodes.Length,
                nativeEdges,
                nativeEdges.Length,
                outputPathIds,
                maxPathSize
            );

            // 경로가 없으면
            if (pathLength <= 0)
            {
                return null;
            }

            // 최종적으로 가져온 경로를 다시 설정

            // 실제 경로만큼만 사용
            var finalPathIds = outputPathIds.Take(pathLength).ToList();

            // 찾은 경로 id 순서대로 각 Node를 찾은 뒤 순서대로 정리
            var finalPath = allDbNodes
                .Where(n => finalPathIds.Contains(n.Id))
                .OrderBy(n => finalPathIds.IndexOf(n.Id))
                .ToList();

            return finalPath;
        }
    }
}
