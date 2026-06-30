# Task 01. `UE_PlayerController`

## 목표
플레이어 프리팹 또는 씬 오브젝트에 기본 이동과 시점 회전을 먼저 붙여, 이후 모든 상호작용 시스템이 기준으로 삼을 탐색 상태를 만든다.

## 이 순서인 이유
- 씬에서 가장 먼저 존재해야 하는 주체가 플레이어다.
- 이후 `UE_InteractionController`, `UE_CuratorGuideController`, `UE_DebugPrototypePanel`이 모두 플레이어 Transform 또는 카메라 기준 참조를 사용한다.
- Inspector 연결도 플레이어 오브젝트 기준으로 시작하는 편이 가장 안전하다.

## 씬 오브젝트 구성
- `Player` 루트 오브젝트
- `Main Camera` 또는 플레이어 하위 카메라
- 필요 시 `CharacterController`

## 구현 범위
- `WASD` 이동
- `Space` 점프
- 마우스 시점 회전
- 감상 중 이동 잠금/복구
- `Old Input`만 사용

## 구현 단계
1. `Assets/Scripts` 적절한 위치에 `UE_PlayerController.cs`를 만든다.
2. public 클래스명과 파일명을 정확히 일치시킨다.
3. 클래스와 주요 함수에 역할 주석을 단다.
4. `Player` 오브젝트에 `UE_PlayerController`를 붙인다.
5. Inspector에서 이동 속도, 점프 높이, 중력, 마우스 감도, 상하 회전 제한값을 `SerializeField`로 노출한다.
6. 카메라 Transform과 이동 처리용 참조를 Inspector로 연결한다.
7. 감상 상태에서 외부 컨트롤러가 호출할 `SetMovementEnabled(bool isEnabled)`를 구현한다.

## Inspector 연결 포인트
- `_cameraTransform`
- `_moveSpeed`
- `_jumpHeight`
- `_gravity`
- `_lookSensitivity`
- `_minPitch`
- `_maxPitch`
- `_characterController` 또는 이동 처리 대상

## 완료 기준
- 씬에서 플레이어 이동과 시점 회전의 기반이 준비된다.
- 다른 컨트롤러가 이동 잠금 API를 호출할 준비가 된다.

## 다음 Task로 넘길 산출물
- 플레이어 오브젝트와 카메라 참조
- 감상 상태 잠금 API 시그니처
- 기본 탐색 상태 기준값
