# Checklist 02. `UE_ExhibitionFlowController`

## 에디터 구성 체크
- [x] `UE_ExhibitionFlowController.cs` 파일명과 public 클래스명이 일치한다.
- [x] 씬에 `ExhibitionFlowController` 오브젝트가 있다.
- [x] 시작 구역 ID가 Inspector에 설정되어 있다.
- [x] 로비, 1~5전시실용 Zone Trigger 참조가 연결되어 있다.
- [x] 구역별 하이라이트, 조명, 사운드 참조 배열이 구성되어 있다.
- [x] 미등록 구역 진입 시 이전 상태 유지 규칙이 코드에 반영되어 있다.
- [x] 클래스와 주요 함수에 역할 설명 주석이 있다.

## Play Mode 검증
- [ ] 미검증: 시작 시 로비 기준 상태와 첫 하이라이트가 적용된다.
- [ ] 미검증: 구역 경계 통과 시 현재 구역 값이 한 번만 갱신된다.
- [ ] 미검증: 로비, 1~5전시실 진입 시 연출이 방 분위기에 맞게 바뀐다.
- [ ] 미검증: `GetCurrentRoomMode()`가 현재 방의 감상 모드를 올바르게 반환한다.
