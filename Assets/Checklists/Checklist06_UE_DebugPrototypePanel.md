# Checklist 06. `UE_DebugPrototypePanel`

## 에디터/구성 체크
- [ ] `UE_DebugPrototypePanel.cs` 파일명과 public 클래스명이 일치한다.
- [ ] 디버그 패널 UI 루트에 컨트롤러가 붙어 있다.
- [ ] 현재 구역, 포커스 대상, 큐레이터 상태, 북마크 수 텍스트 참조가 연결돼 있다.
- [ ] `UE_ExhibitionFlowController`, `UE_InteractionController`, `UE_CuratorGuideController`, `UE_ArtworkExperienceController` 참조가 연결돼 있다.
- [ ] 참조 누락 시 `None` 표시 방어 로직이 있다.
- [ ] 일반 플레이에서 숨김 처리할 기본 규칙이 있다.
- [ ] 클래스와 주요 함수에 역할 설명 주석이 있다.

## Play Mode 검증
- [ ] 미검증: 현재 구역 표시가 실제 플레이 위치와 일치한다.
- [ ] 미검증: 포커스 대상 표시가 실제 감상 대상과 일치한다.
- [ ] 미검증: 큐레이터 재생 상태 표시가 실제 해설 상태와 일치한다.
- [ ] 미검증: 북마크 수가 감상 UI 내부 상태와 일치한다.
- [ ] 미검증: 일반 플레이 시 패널 숨김/표시 전환이 정상 동작한다.
