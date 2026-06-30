# Task 02. `UE_ExhibitionFlowController`

## 목표
로비와 1~5전시실 전체 구역 흐름과 하이라이트 기준을 먼저 세워서 이후 인터랙션과 큐레이터가 현재 방 상태를 공통으로 참조하게 만든다.

## 이 순서인 이유
- 플레이어가 준비된 다음에는 플레이어가 어느 구역에 있는지 판단할 흐름 컨트롤러가 필요하다.
- `UE_InteractionController`, `UE_ArtworkExperienceController`, `UE_CuratorGuideController`가 현재 전시실 모드 정보를 참조할 수 있어야 한다.
- Unity 씬에서는 구역 트리거, 하이라이트 오브젝트, 연출 참조를 먼저 연결해두는 편이 후속 작업 충돌이 적다.

## 씬 오브젝트 구성
- `ExhibitionFlowController`
- 로비, 1~5전시실용 Zone Trigger 오브젝트
- 하이라이트 경로 또는 대표 오브젝트 참조
- 조명, 사운드, 연출용 참조 오브젝트

## 구현 범위
- 시작 구역 초기화
- 구역 진입 감지 후 현재 구역 갱신
- 구역별 연출/하이라이트 전환
- 현재 방의 대표 감상 모드 반환

## 구현 단계
1. `UE_ExhibitionFlowController.cs`를 만든다.
2. 로비, 1~5전시실을 전체 경계 감지 구역으로 정의한다.
3. 각 전시실 트리거는 전시실 바닥 중심과 크기에 맞춘 `BoxCollider`를 사용한다.
4. `InitializeFlow()`, `EnterZone(string zoneId)`, `ApplyZonePresentation()`, `GetCurrentRoomMode()`를 구현한다.
5. 빈 GameObject `ExhibitionFlowController`에 스크립트를 붙인다.
6. Inspector에서 시작 구역 ID, 로비와 1~5전시실 Zone Trigger, 하이라이트 대상, 연출 참조를 연결한다.
7. 미등록 구역 진입 시 이전 상태 유지 경고 규칙을 넣는다.

## Inspector 연결 포인트
- `_startZoneId`
- `_zoneDefinitions`
- `_highlightTargets`
- `_zoneLights`
- `_zoneAudioSources`

## 완료 기준
- 현재 구역과 대표 감상 모드를 다른 클래스가 조회할 수 있다.
- 로비와 핵심 전시실의 연출 전환 기준이 문서상 고정된다.

## 다음 Task로 넘길 산출물
- 현재 구역 조회 API
- 전시실별 감상 모드 정의
- Zone Trigger와 하이라이트 참조 목록
