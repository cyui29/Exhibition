# Task 03. `UE_ArtworkExperienceController`

## 목표
작품 감상 UI와 확대/비교/회전/북마크 흐름을 한곳에 모아, 상호작용 컨트롤러가 대상을 넘기면 바로 감상 화면을 열 수 있게 준비한다.

## 이 순서인 이유
- 실제 클릭 감지는 나중에 붙여도 되지만, 클릭 이후 무엇이 열리는지는 먼저 준비돼 있어야 한다.
- `UE_InteractionController`가 연결할 최종 수신처를 먼저 만들어두면 Inspector 연결이 단순해진다.
- 감상 UI 슬롯, 버튼, 패널 구조를 미리 고정해야 후속 작업자가 씬 연결을 안정적으로 할 수 있다.

## 씬 오브젝트 구성
- `Canvas`
- 작품 정보 패널
- 확대 패널
- 비교 보기 패널
- 북마크 표시 UI

## 구현 범위
- 작품 제목/설명/조작 안내 표시
- 확대 상태 토글
- 비교 보기 토글
- 회전 가능 오브젝트 드래그 처리
- 북마크 추가/해제
- 감상 종료 시 상태 정리

## 구현 단계
1. `UE_ArtworkExperienceController.cs`를 만든다.
2. 클래스와 주요 함수에 역할 주석을 단다.
3. 감상 UI에서 공통으로 쓸 텍스트와 패널 참조를 `SerializeField`로 노출한다.
4. `ShowArtwork()`, `ToggleZoom()`, `ToggleCompare()`, `HandleObjectRotation()`, `ToggleBookmark()`, `CloseArtwork()`를 구현한다.
5. 빈 GameObject 또는 UI 루트에 스크립트를 붙인다.
6. Inspector에서 각 UI 패널, 버튼, 텍스트, 회전 대상 루트를 연결한다.
7. 지원하지 않는 기능 버튼은 숨기도록 기본 규칙을 넣는다.
8. 감상 종료 시 `UE_PlayerController`에 이동 복구를 요청할 수 있도록 참조 슬롯을 둔다.

## Inspector 연결 포인트
- `_artworkPanel`
- `_titleText`
- `_descriptionText`
- `_hintText`
- `_zoomPanel`
- `_comparePanel`
- `_bookmarkIndicator`
- `_playerController`

## 완료 기준
- 작품 데이터만 들어오면 감상 UI를 열고 닫을 준비가 된다.
- 작품 옵션에 따라 보이는 기능만 선택적으로 활성화할 수 있다.

## 다음 Task로 넘길 산출물
- 감상 시작 API
- 감상 종료 API
- 작품 옵션별 UI 토글 규칙
