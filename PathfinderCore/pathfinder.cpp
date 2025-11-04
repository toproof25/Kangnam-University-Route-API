#include "pch.h"
#include "pathfinder.h"
#include <vector>
#include <unordered_map>
#include <queue>
#include <cmath>
#include <limits>
#include <algorithm>

// 두 GPS 좌표 간의 거리를 미터로 계산 (하버사인 공식 적용함)
double getHaversineDistance(double lat1, double lon1, double lat2, double lon2) {
    constexpr double R = 6371e3;
    double phi1 = lat1 * 3.141592653589793 / 180.0;
    double phi2 = lat2 * 3.141592653589793 / 180.0;
    double deltaPhi = (lat2 - lat1) * 3.141592653589793 / 180.0;
    double deltaLambda = (lon2 - lon1) * 3.141592653589793 / 180.0;

    double a = sin(deltaPhi / 2) * sin(deltaPhi / 2) +
        cos(phi1) * cos(phi2) *
        sin(deltaLambda / 2) * sin(deltaLambda / 2);
    double c = 2 * atan2(sqrt(a), sqrt(1 - a));

    return R * c;
}

// 특정 좌표에서 가장 가까운 노드 ID를 찾음
int findClosestNodeId(Point p, Node* nodes, int nodeCount) {
    int closestNodeId = -1;
    double minDistance = (std::numeric_limits<double>::max)();

    for (int i = 0; i < nodeCount; ++i) {
        double distance = getHaversineDistance(p.lat, p.lng, nodes[i].lat, nodes[i].lng);
        if (distance < minDistance) {
            minDistance = distance;
            closestNodeId = nodes[i].id;
        }
    }
    return closestNodeId;
}

// A* 알고리즘의 우선순위 큐에 들어갈 요소 정의
struct AStarNode {
    int nodeId;
    float fCost; // fCost =gCost + hCost

    // 우선순위 큐는 fCost가 가장 작은 것을 top으로 유지해야 하므로, 비교 연산자를 반대로 정의
    bool operator>(const AStarNode& other) const {
        return fCost > other.fCost;
    }
};

// C# 호출할 함수
// allNodes : C#코드에서 설정한 경로 목록
// outPathNodeIds : C++에서 저장한 데이터를 C#에서도 사용할 수 있도록 포인터를 사용함 (같은 메모리 주소에 읽기/쓰기)
int FindPath(Point startPoint, Point endPoint, Node* allNodes, int nodeCount, Edge* allEdges, int edgeCount, int* outPathNodeIds, int maxPathSize) {

    // C#에서 가져온 경로를 C++에서 사용하기 위해 저장
    std::unordered_map<int, Node> nodeMap;
    for (int i = 0; i < nodeCount; ++i) {
        nodeMap[allNodes[i].id] = allNodes[i];
    }

    std::unordered_map<int, std::vector<Edge>> adjacencyList;
    for (int i = 0; i < edgeCount; ++i) {
        adjacencyList[allEdges[i].sourceNodeId].push_back(allEdges[i]);
    }

    // 출발/목적지와 가장 가까운 노드 탐색
    int startNodeId = findClosestNodeId(startPoint, allNodes, nodeCount);
    int endNodeId = findClosestNodeId(endPoint, allNodes, nodeCount);
    if (startNodeId == -1 || endNodeId == -1) return -1; // 탐색 실패

    // A* 알고리즘
    std::priority_queue<AStarNode, std::vector<AStarNode>, std::greater<AStarNode>> openList;
    std::unordered_map<int, int> parentMap;
    std::unordered_map<int, float> gCost;

    Node& endNodeRef = nodeMap[endNodeId];

    gCost[startNodeId] = 0;
    openList.push({ startNodeId, (float)getHaversineDistance(nodeMap[startNodeId].lat, nodeMap[startNodeId].lng, endNodeRef.lat, endNodeRef.lng) });

    while (!openList.empty()) {
        int currentId = openList.top().nodeId;
        openList.pop();

        if (currentId == endNodeId) {
            // 경로 탐색 성공, 경로 역추적 시작
            std::vector<int> path;
            int curr = endNodeId;
            while (curr != startNodeId) {
                path.push_back(curr);
                if (parentMap.find(curr) == parentMap.end()) return -1; // 경로 재구성 실패
                curr = parentMap[curr];
            }
            path.push_back(startNodeId);
            std::reverse(path.begin(), path.end());

            if (path.size() > (size_t)maxPathSize) return -2; // 경로가 너무 많다...

            // C#으로 결과를 복사
            for (size_t i = 0; i < path.size(); ++i) {
                outPathNodeIds[i] = path[i];
            }
            return (int)path.size(); // 경로 길이 반환
        }

        // 이웃 노드 탐색
        if (adjacencyList.find(currentId) == adjacencyList.end()) continue;

        for (const auto& edge : adjacencyList[currentId]) {
            int neighborId = edge.targetNodeId;
            float tentativeGCost = gCost[currentId] + edge.cost;

            if (gCost.find(neighborId) == gCost.end() || tentativeGCost < gCost[neighborId]) {
                parentMap[neighborId] = currentId;
                gCost[neighborId] = tentativeGCost;
                Node& neighborNodeRef = nodeMap[neighborId];
                float hCost = (float)getHaversineDistance(neighborNodeRef.lat, neighborNodeRef.lng, endNodeRef.lat, endNodeRef.lng);
                openList.push({ neighborId, tentativeGCost + hCost });
            }
        }
    }

    return -1; // 탐색 실패
}