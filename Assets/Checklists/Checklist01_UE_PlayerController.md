# Checklist 01. `UE_PlayerController`

## 에디터/구성 체크
- [x] `UE_PlayerController.cs` 파일명과 public 클래스명이 일치한다.
- [x] `Player` 오브젝트에 `UE_PlayerController`가 붙어 있다.
- [x] 이동 속도, 마우스 감도, 상하 회전 제한값이 Inspector에 노출돼 있다.
- [x] 점프 높이와 중력 값이 Inspector에 노출돼 있다.
- [x] 플레이어 카메라 Transform 참조가 Inspector에 연결돼 있다.
- [x] 감상 상태 잠금용 `SetMovementEnabled(bool)` 공개 메서드가 정의돼 있다.
- [x] 클래스와 주요 함수에 역할 설명 주석이 있다.

## Play Mode 검증
- [ ] 미검증: `WASD` 입력으로 의도한 속도로 이동한다.
- [ ] 미검증: `Space` 입력으로 바닥에 있을 때 점프한다.
- [ ] 미검증: 마우스 이동에 따라 시점이 정상 회전한다.
- [ ] 미검증: 감상 상태 진입 시 이동 입력만 잠기고 UI 입력은 유지된다.
- [ ] 미검증: 감상 상태 종료 시 이동이 즉시 복구된다.
- [ ] 미검증: 입력이 없는 프레임에서 미끄러짐 없이 정지한다.
