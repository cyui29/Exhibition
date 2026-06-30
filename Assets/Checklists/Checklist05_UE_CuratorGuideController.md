# Checklist 05. `UE_CuratorGuideController`

## 에디터/구성 체크
- [ ] `UE_CuratorGuideController.cs` 파일명과 public 클래스명이 일치한다.
- [ ] `Curator` 오브젝트에 컨트롤러가 붙어 있다.
- [ ] 플레이어 Transform, 자막 UI, AudioSource 참조가 Inspector에 연결돼 있다.
- [ ] `UE_ExhibitionFlowController` 참조가 연결돼 있다.
- [ ] 로비, 1전시실, 5전시실용 안내 데이터가 최소 1개 이상 등록돼 있다.
- [ ] 자동 안내 1회 재생 기록 구조가 코드에 반영돼 있다.
- [ ] 클래스와 주요 함수에 역할 설명 주석이 있다.

## Play Mode 검증
- [ ] 미검증: 구역 첫 진입 시 자동 안내가 한 번만 재생된다.
- [ ] 미검증: `Q` 키 호출 시 현재 구역 기준 안내가 재생된다.
- [ ] 미검증: 큐레이터가 플레이어 근처 지정 거리로 이동한 뒤 안내를 시작한다.
- [ ] 미검증: 재호출 시 이전 자막과 음성이 남지 않는다.
- [ ] 미검증: 음성이 없어도 자막 안내는 유지된다.
