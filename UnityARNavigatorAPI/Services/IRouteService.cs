using UnityARNavigatorAPI.Models;

namespace UnityARNavigatorAPI.Services
{
    // C++에서 구현한 구조체와 동일하게 구현
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct Point
    {
        public double lat;
        public double lng;
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct NativeNode
    {
        public int id;
        public double lat;
        public double lng;
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct NativeEdge
    {
        public int sourceNodeId;
        public int targetNodeId;
        public float cost;
    }




    public interface IRouteService
    {
        List<Node>? FindOptimalPath(Point startPoint, Point endPoint);
    }
}
