# Task 04. `UE_InteractionController`

## 목표
플레이어 시선 중앙 레이캐스트로 작품/오브젝트를 감지하고, 감지된 데이터를 `UE_ArtworkExperienceController`로 넘겨 포커스 진입을 연결한다.

## 이 순서인 이유
- 플레이어와 감상 UI가 준비된 뒤에야 상호작용 흐름을 안전하게 연결할 수 있다.
- 이 클래스는 카메라, 감상 UI, 전시 흐름의 교차점이라 앞선 task 산출물이 모두 필요하다.
- Inspector에서도 참조 연결량이 가장 많아, 기반 시스템이 먼저 안정돼야 한다.

## 씬 오브젝트 구성
- 플레이어 카메라
- 상호작용 가능한 작품/오브젝트
- 대상별 메타데이터 보관 컴포넌트 또는 구조
- 포커스 안내 UI

## 구현 범위
- 시선 중앙 대상 감지
- 상호작용 안내 표시
- 클릭 시 포커스 진입
- 감상 종료 시 포커스 해제

## 구현 단계
1. `UE_InteractionController.cs`를 만든다.
2. 레이캐스트 거리, 레이어 마스크, 안내 UI 참조를 `SerializeField`로 노출한다.
3. `DetectTarget()`, `FocusTarget()`, `ClearFocus()`를 구현한다.
4. 플레이어 또는 카메라 기준 오브젝트에 스크립트를 붙인다.
5. Inspector에서 카메라, 레이어 마스크, 포커스 UI, `UE_ArtworkExperienceController`, 필요 시 `UE_ExhibitionFlowController`를 연결한다.
6. 대상 데이터가 비어 있으면 감상 UI를 열지 않는 방어 로직을 넣는다.
7. 감상 시작 시 `UE_PlayerController.SetMovementEnabled(false)` 호출 경로를 연결한다.

## Inspector 연결 포인트
- `_cameraTransform`
- `_interactionDistance`
- `_interactionLayerMask`
- `_focusPromptRoot`
- `_artworkExperienceController`
- `_playerController`
- `_exhibitionFlowController`

## 완료 기준
- 상호작용 가능한 대상만 포커스 대상으로 잡힌다.
- 감상 시작과 해제가 플레이어 잠금 및 UI 오픈과 연결된다.

## 다음 Task로 넘길 산출물
- 현재 포커스 대상 상태
- 감상 진입/해제 이벤트 흐름
- 상호작용 안내 UI 표시 기준
