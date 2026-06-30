# Checklist 04. `UE_InteractionController`

## 에디터 구성 체크
- [x] `UE_InteractionController.cs` 파일명과 public 클래스명이 일치한다.
- [x] 플레이어 또는 카메라 기준 오브젝트에 컨트롤러가 부착되어 있다.
- [x] 카메라 Transform, 상호작용 거리, 레이어 마스크가 Inspector에서 설정되어 있다.
- [x] 포커스 안내 UI 참조가 연결되어 있다.
- [x] `UE_ArtworkExperienceController`와 `UE_PlayerController` 참조가 연결되어 있다.
- [x] 대상 데이터가 비어 있으면 UI를 열지 않는 방어 로직이 있다.
- [x] 클래스와 주요 함수에 역할 설명 주석이 있다.

## Play Mode 검증
- [ ] 미검증: 상호작용 가능한 대상만 안내 UI가 표시된다.
- [ ] 미검증: 대상이 없거나 거리 밖이면 클릭 입력이 무시된다.
- [ ] 미검증: 클릭 시 감상 UI 진입과 플레이어 이동 잠금이 함께 동작한다.
- [ ] 미검증: 감상 종료 시 UI 해제와 이동 복구가 정상 동작한다.
