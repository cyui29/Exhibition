# Task 05. `UE_CuratorGuideController`

## 목표
구역 첫 진입 자동 안내와 `Q` 키 수동 호출을 붙여, 로비와 핵심 전시실의 감상 포인트를 플레이 흐름 안에서 보조한다.

## 이 순서인 이유
- 큐레이터는 플레이어 위치와 현재 구역 정보를 함께 알아야 하므로 앞선 두 시스템이 선행돼야 한다.
- 작품 감상 흐름이 연결된 뒤에야 큐레이터 코멘트의 개입 지점을 정할 수 있다.
- 씬 오브젝트와 자막 UI, 음성 참조 연결이 비교적 독립적이라 후반에 붙이는 것이 안전하다.

## 씬 오브젝트 구성
- `Curator`
- 자막 UI
- 음성 AudioSource
- 구역별 안내 데이터

## 구현 범위
- 첫 진입 자동 안내 1회 재생
- `Q` 키 수동 호출
- 플레이어 근처 이동
- 자막/음성 상태 정리

## 구현 단계
1. `UE_CuratorGuideController.cs`를 만든다.
2. 구역별 안내 데이터 구조를 최소 단위로 정의한다.
3. `PlayZoneGuide(string zoneId)`, `CallCurator()`, `MoveNearPlayer()`, `StopGuide()`를 구현한다.
4. 큐레이터 오브젝트에 스크립트를 붙인다.
5. Inspector에서 플레이어 Transform, `UE_ExhibitionFlowController`, 자막 텍스트, AudioSource, 구역별 데이터 목록을 연결한다.
6. 자동 안내는 구역 첫 진입 1회만 재생되도록 기록 구조를 둔다.
7. 재호출 시 기존 자막/음성을 정리하고 새 안내로 교체한다.

## Inspector 연결 포인트
- `_playerTransform`
- `_exhibitionFlowController`
- `_subtitleRoot`
- `_subtitleText`
- `_voiceAudioSource`
- `_zoneGuideEntries`
- `_spawnDistanceFromPlayer`

## 완료 기준
- 로비, 1전시실, 5전시실 기준의 자동/수동 해설 흐름이 준비된다.
- 큐레이터 호출이 감상 흐름을 끊지 않도록 상태 정리 규칙이 고정된다.

## 다음 Task로 넘길 산출물
- 현재 큐레이터 재생 상태
- 자동 재생 완료 구역 기록
- 자막/음성 갱신 API
