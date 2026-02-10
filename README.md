# Hangul Block Splitter

## Korean Follows Below / 한국어는 아래에 있습니다

## English

Hangul Block Splitter is a small Windows app I made mainly for blind screen reader users who are learning Hangul.

Its main purpose is to show which letters make up a Hangul block. For example, it can split `한` into `ㅎㅏㄴ`.

Screen readers such as NVDA do not currently provide this kind of Hangul block breakdown, so blind learners can have difficulty understanding how to write Hangul correctly. I built this tool for my own learning, and I am sharing it so others facing the same issue can use it too.

### Features

- Splits Hangul syllable blocks into individual letters.
- Leaves non-Hangul text unchanged.
- Optional complex-letter split: `ㅘ` -> `ㅗㅏ`, `ㄳ` -> `ㄱㅅ`, `ㅄ` -> `ㅂㅅ`, etc.
- Optional spaces between output letters.
- Optional live update while typing.

### Build and Run

- Build: `dotnet build HangulBlockSplitter.sln -c Release`
- Run (dev): `dotnet run --project .\HangulBlockSplitter.WinForms.csproj`
- Output EXE (Release): `bin\Release\net8.0-windows\HangulBlockSplitter.WinForms.exe`

### Accessibility

- Uses native WinForms controls with explicit labels.
- Supports keyboard navigation and shortcut keys.
- Includes status feedback for copy and clear actions.

### License

This project is published under the **[GNU General Public License v3.0 (GPL-3.0)](https://www.gnu.org/licenses/gpl-3.0.en.html)**.

## 한국어

Hangul Block Splitter는 한글을 배우는 시각장애인 스크린 리더 사용자들을 위해 만든 작은 Windows 앱입니다.

이 프로그램의 핵심 목적은 한글 음절 블록이 어떤 글자들로 이루어졌는지 알려주는 것입니다. 예를 들어 `한`을 `ㅎㅏㄴ`으로 분해할 수 있습니다.

NVDA 같은 스크린 리더는 현재 이러한 한글 블록 분해 기능을 제공하지 않기 때문에, 시각장애인 학습자가 한글을 어떻게 써야 하는지 이해하는 데 어려움을 겪을 수 있습니다. 이 도구는 원래 제 학습을 위해 만들었고, 비슷한 문제를 겪는 다른 분들도 사용할 수 있도록 공개합니다.

### 기능

- 한글 음절 블록을 개별 글자로 분해합니다.
- 한글이 아닌 텍스트는 그대로 유지합니다.
- 겹글자/복합 글자 분해 옵션: `ㅘ` -> `ㅗㅏ`, `ㄳ` -> `ㄱㅅ`, `ㅄ` -> `ㅂㅅ` 등
- 분해 결과 글자 사이 공백 삽입 옵션
- 입력 중 실시간 업데이트 옵션

### 빌드 및 실행

- 빌드: `dotnet build HangulBlockSplitter.sln -c Release`
- 실행(개발): `dotnet run --project .\HangulBlockSplitter.WinForms.csproj`
- Release 실행 파일: `bin\Release\net8.0-windows\HangulBlockSplitter.WinForms.exe`

### 접근성

- 명시적인 레이블이 있는 기본 WinForms 컨트롤 사용
- 키보드 탐색 및 단축키 지원
- 복사/지우기 동작에 대한 상태 피드백 제공

### 라이선스

이 프로젝트는 **[GNU General Public License v3.0 (GPL-3.0)](https://www.gnu.org/licenses/gpl-3.0.en.html)** 라이선스로 공개됩니다.
