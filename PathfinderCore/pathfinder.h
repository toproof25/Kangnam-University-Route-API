#pragma once 

// C#과 같은 데이터를 처리하기 위해 동일한 형식의 구조체를 사용함
struct Point {
    double lat;
    double lng;
};

struct Node {
    int id;
    double lat;
    double lng;
};

struct Edge {
    int sourceNodeId;
    int targetNodeId;
    float cost;
};

// C#에서 사용할 함수를 설정
extern "C" __declspec(dllexport) int FindPath(
    Point startPoint,       // 입력: 출발지 좌표
    Point endPoint,         // 입력: 목적지 좌표
    Node* allNodes,         // 입력: DB에서 가져온 모든 노드 배열의 시작 주소
    int nodeCount,          // 입력: 전체 노드 개수
    Edge* allEdges,         // 입력: DB에서 가져온 모든 간선 배열의 시작 주소
    int edgeCount,          // 입력: 전체 간선 개수
    int* outPathNodeIds,    // 출력: 결과를 담아갈 경로 노드 ID 배열의 시작 주소
    int maxPathSize         // 입력: outPathNodeIds 배열의 최대 크기
);