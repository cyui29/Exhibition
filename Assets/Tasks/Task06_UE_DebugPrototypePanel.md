# Task 06. `UE_DebugPrototypePanel`

## 목표
현재 구역, 포커스 대상, 큐레이터 상태, 북마크 수를 빠르게 확인할 수 있는 개발용 패널을 마지막에 붙여 통합 검증을 돕는다.

## 이 순서인 이유
- 디버그 패널은 앞선 모든 시스템의 상태를 읽어야 해서 가장 마지막이 자연스럽다.
- 실제 전시 기능을 만들기보다 현재 연결 상태를 확인하는 용도이므로 종속 관계가 모두 정리된 뒤 붙이는 편이 효율적이다.

## 씬 오브젝트 구성
- 개발용 Debug Canvas 또는 패널
- 텍스트 항목 4종 이상

## 구현 범위
- 현재 구역 표시
- 현재 포커스 대상 표시
- 큐레이터 재생 상태 표시
- 북마크 수 표시
- 패널 표시/숨김

## 구현 단계
1. `UE_DebugPrototypePanel.cs`를 만든다.
2. `RefreshDebugInfo()`, `SetVisible(bool isVisible)`를 구현한다.
3. 개발용 UI 루트에 스크립트를 붙인다.
4. Inspector에서 `UE_ExhibitionFlowController`, `UE_InteractionController`, `UE_CuratorGuideController`, `UE_ArtworkExperienceController` 참조와 각 텍스트 UI를 연결한다.
5. 참조가 비어 있을 때는 `None`으로 표시하도록 방어 로직을 넣는다.
6. 일반 플레이 시 숨길 수 있는 토글 키 또는 기본 비활성 상태를 정한다.

## Inspector 연결 포인트
- `_zoneText`
- `_focusTargetText`
- `_curatorStateText`
- `_bookmarkCountText`
- `_exhibitionFlowController`
- `_interactionController`
- `_curatorGuideController`
- `_artworkExperienceController`

## 완료 기준
- 핵심 상태를 씬 안에서 빠르게 확인할 수 있다.
- 실제 전시 로직을 건드리지 않고 검증 보조 역할만 수행한다.

## 다음 Task로 넘길 산출물
- 통합 상태 확인 패널
- 누락 참조 확인용 방어 출력
