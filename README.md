# RTSP Simulator

**Tiếng Việt** · [English](README.en.md)

![Windows x64](https://img.shields.io/badge/Windows-10%20x64-0078D4?logo=windows) ![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4) ![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022-5C2D91) ![RTSP](https://img.shields.io/badge/RTSP-H.264-147D92)

**Biến video hoặc thư mục ảnh trên máy tính thành camera ảo phát trực tiếp qua RTSP.**

RTSP Simulator là ứng dụng Windows giúp kiểm thử các hệ thống camera mà không cần camera IP thật. Bạn có thể dùng video đã ghi hoặc bộ ảnh có sẵn để mô phỏng hiện trường, kiểm tra phần mềm xem camera, hoặc thử nghiệm hệ thống AI nhận diện hình ảnh với dữ liệu có thể lặp lại.

Có thể dùng để **test nhanh VietANPR, VietParking, SmartEye và các phần mềm khác của VisComSolution mà không cần camera thật.**

![RTSP Simulator — mô phỏng camera giao thông từ video](docs/images/video-demo.png)

*Ảnh minh họa giao diện với dữ liệu giao thông mẫu, không phải ảnh chụp phiên bản phát hành.*

## Nội dung

- [Tính năng](#tính-năng)
- [Yêu cầu hệ thống](#yêu-cầu-hệ-thống)
- [Cài đặt](#cài-đặt)
- [Hướng dẫn sử dụng](#hướng-dẫn-sử-dụng)
- [Cấu hình camera](#cấu-hình-camera)
- [Xem camera từ máy tính khác](#xem-camera-từ-máy-tính-khác)
- [Xử lý lỗi thường gặp](#xử-lý-lỗi-thường-gặp)

## Tính năng

| Tính năng | Mô tả dễ hiểu |
|---|---|
| Phát video | Phát lặp lại video có sẵn dưới dạng camera RTSP. |
| Phát thư mục ảnh | Biến ảnh tĩnh thành luồng video liên tục; chuyển ảnh thủ công hoặc tự động. |
| RTSP server tích hợp | Không cần chạy riêng `mediamtx.exe` hay `ffmpeg.exe`. Ứng dụng sử dụng các thành phần RTSP và FFmpeg tích hợp. |
| H.264 | Luồng video RTSP H.264 tương thích với các trình xem hỗ trợ định dạng này. |
| Direct | Tái sử dụng dữ liệu H.264 phù hợp mà không mã hóa lại luồng phát. |
| Transcode | Mã hóa lại sang H.264, tùy chỉnh độ phân giải, FPS và bitrate. |
| Xem trước | Xem nội dung nguồn, sao chép địa chỉ RTSP, bắt đầu và dừng phát. |
| Luồng độc lập | Camera Folder và Video có thể hoạt động độc lập qua các cổng khác nhau. |
| Lưu cấu hình | Giữ lại cấu hình camera khi đóng ứng dụng bình thường. |

Phù hợp để kiểm thử phần mềm camera, VMS/NVR, demo nhận diện biển số (ANPR), nhận diện khuôn mặt, phát hiện đối tượng và tái hiện tình huống kiểm thử. Cần xác nhận khả năng tương thích với từng phần mềm nhận luồng cụ thể.

## Yêu cầu hệ thống

| Thành phần | Yêu cầu / khuyến nghị |
|---|---|
| Hệ điều hành | Windows 10 x64. Windows 11 x64 là mục tiêu tương thích hợp lý nhưng chưa được kiểm chứng ở đây. |
| .NET Framework | 4.7.2 Developer Pack để build; runtime 4.7.2 hoặc bản 4.x tương thích để chạy. |
| Công cụ build | Visual Studio 2022 với workload **.NET desktop development**. |
| CPU / RAM | CPU 64-bit; RAM 8 GB là mức khuyến nghị ban đầu, không phải cấu hình tối thiểu đã benchmark. |
| GPU | Không bắt buộc; bộ mã hóa phần cứng và driver phù hợp có thể giảm tải CPU khi Transcode. |
| Mạng | Chỉ cần kết nối mạng khi xem từ thiết bị khác. Cho phép cổng RTSP trên mạng tin cậy. |
| Phần mềm xem | VLC hoặc ứng dụng hỗ trợ RTSP H.264 để kiểm tra. |

Nếu đã có bộ ứng dụng được build đầy đủ, người dùng chỉ cần runtime phù hợp, không cần cài Visual Studio.

## Cài đặt

### Bước 1. Tải dự án về máy

Truy cập [GitHub — RTSP_Simulator](https://github.com/thigiacmaytinh/RTSP_Simulator).

- **Cách đơn giản nhất (không cần Git):** Nhấn nút **Code** màu xanh → **Download ZIP**. Sau khi tải xong, nhấp chuột phải vào file ZIP, chọn **Extract All...** (Giải nén tất cả), rồi mở thư mục vừa giải nén.
- **Nếu đã cài Git:** Mở Command Prompt hoặc Terminal tại thư mục muốn lưu dự án và chạy lệnh sau:

  ```bash
  git clone https://github.com/thigiacmaytinh/RTSP_Simulator.git
  ```

  Sau đó mở thư mục `RTSP_Simulator` vừa tải về.

### Bước 2. Mở dự án bằng Visual Studio 2022

1. Đảm bảo máy đã cài Visual Studio 2022 với workload **.NET desktop development** và **.NET Framework 4.7.2 Developer Pack**.
2. Trong thư mục dự án đã tải về, tìm file có đuôi `.sln` và nhấp đúp để mở bằng Visual Studio 2022.
3. Trên thanh công cụ, chọn cấu hình **Release** và nền tảng **x64**.

### Bước 3. Build và chạy phần mềm

1. Chọn **Build → Build Solution** (hoặc nhấn `Ctrl+Shift+B`).
2. Kiểm tra cửa sổ Output: quá trình build phải hoàn tất thành công, không có lỗi.
3. Nhấn `Ctrl+F5` để chạy RTSP Simulator.
4. Sau khi build thành công, bạn cũng có thể mở trực tiếp `Simulator.exe` trong thư mục đầu ra của dự án mà không cần mở Visual Studio.

> Giải nén đầy đủ dự án trước khi mở file `.sln`. Giữ nguyên các file đi kèm trong thư mục đầu ra khi chạy ứng dụng.

## Hướng dẫn sử dụng

Camera ảo hoạt động tương tự camera IP: ứng dụng tạo luồng video và phần mềm xem kết nối qua một địa chỉ RTSP. Địa chỉ `127.0.0.1` nghĩa là chính máy tính đang chạy ứng dụng.

### 1. Phát video từ một file

1. Mở ứng dụng, chọn tab **Video**.
2. Chọn camera, sau đó chọn hoặc nhập đường dẫn video tại **Input video**. Nên thử trước với file MP4 H.264.
3. Mở **Settings**, chọn **Mode = Auto**; giữ Width, Height và FPS bằng `0` nếu muốn sử dụng thông số gốc. Nhấn **OK**.
4. Nhấn **Start** bên cạnh Input video và chờ trạng thái phát luồng.
5. Nhấn **Copy URL**. Với cấu hình mới mặc định, địa chỉ thường là `rtsp://127.0.0.1:8556/cam2`.
6. Dán địa chỉ vào phần mềm xem camera. Video tự lặp lại đến khi nhấn **Stop**.

### 2. Phát ảnh từ thư mục

![Minh họa tab Folder với bộ ảnh giao thông mẫu](docs/images/folder-demo.png)

*Ảnh minh họa được dựng theo bố cục giao diện ứng dụng.*

1. Chọn tab **Folder**, chọn thư mục ảnh tại **Input folder**.
2. Chọn ảnh trong danh sách hoặc dùng **Previous** (ảnh trước), **Next** (ảnh tiếp theo). Danh sách có ảnh thu nhỏ và phân trang.
3. Muốn tự động chuyển ảnh, bật **Auto next** rồi đặt thời gian theo mili giây. Ví dụ `3000 ms` tương đương 3 giây. Bỏ chọn nếu muốn giữ nguyên ảnh.
4. Nếu cần đổi độ phân giải hoặc FPS, mở **Settings**. Sử dụng Auto hoặc Transcode.
5. Nhấn **Start**, chờ trạng thái phát luồng, rồi nhấn **Copy URL**. Địa chỉ mặc định thường là `rtsp://127.0.0.1:8555/cam1`.
6. Dán URL vào phần mềm xem. Có thể chuyển ảnh trong lúc phát. Nhấn **Stop** để kết thúc.

Hỗ trợ ảnh `.jpg`, `.jpeg`, `.png`, `.bmp`, `.gif`, `.tif`, `.tiff`. Chỉ đọc ảnh trong thư mục đã chọn, không quét thư mục con; sắp xếp theo đường dẫn. Ảnh giữ tỷ lệ khung hình và được thêm viền đen nếu cần. Một ảnh được phát liên tục như video cho đến khi chuyển ảnh khác.

> **Lưu ý:** Lệnh **Delete image** xóa file ảnh gốc sau khi xác nhận, không chỉ xóa khỏi danh sách. Nên dùng bản sao dữ liệu thử nghiệm và dừng camera sử dụng thư mục trước khi xóa.

### 3. Xem luồng bằng VLC

1. Mở VLC Media Player.
2. Chọn **Media → Open Network Stream** hoặc nhấn `Ctrl+N`.
3. Dán URL vừa sao chép bằng **Copy URL**.
4. Nhấn **Play**. Nếu không xem được, kiểm tra trạng thái camera đã phát luồng hay chưa.

## Cấu hình camera

Dừng camera trước khi thay đổi Settings. Địa chỉ RTSP có dạng `rtsp://<host>:<port>/<name>`.

| Thông số | Ý nghĩa | Giá trị mặc định / hợp lệ |
|---|---|---|
| Name | Tên camera trong địa chỉ RTSP | 1–64 ký tự ASCII gồm chữ, số, `_`, `-` |
| Port | Cổng kết nối của camera | 1024–65535; không trùng camera khác |
| Mode | Cách xử lý video | Auto (mặc định), Direct, Transcode |
| Width / Height | Chiều rộng / chiều cao khung hình | `0 × 0` = thông số video gốc hoặc 1920 × 1080 cho Folder; nếu tùy chỉnh, cả hai phải là số chẵn dương, tối đa 7680 × 4320 |
| FPS | Số khung hình mỗi giây | `0` = FPS gốc hoặc 15 cho Folder; nếu tùy chỉnh, 1–120 |
| Bitrate (kbps) | Lượng dữ liệu mục tiêu khi mã hóa | Mặc định 4000; khoảng 100–100000 |
| Encoder | Bộ mã hóa H.264 | Khuyến nghị `auto` |
| Source | Đường dẫn nguồn | File video hoặc thư mục ảnh tồn tại và có quyền đọc |
| Auto next | Tự chuyển ảnh (Folder) | Mặc định tắt |
| Interval | Thời gian hiển thị một ảnh | 3000 ms trong cấu hình nguồn; khoảng 100–86400000 ms |

### Chọn chế độ nào?

| Chế độ | Khi nào sử dụng |
|---|---|
| **Auto** | Khuyến nghị cho đa số người dùng. Tự chọn Direct nếu video H.264 phù hợp; chuyển sang mã hóa lại nếu không phù hợp hoặc kiểm tra ban đầu thất bại. Folder luôn cần mã hóa. |
| **Direct** | Chỉ dùng với video H.264 phù hợp, giữ nguyên độ phân giải và FPS, có parameter set và keyframe sử dụng được. Giảm công việc mã hóa; bitrate và encoder không thay đổi luồng đã nén. |
| **Transcode** | Khi cần đổi độ phân giải, FPS, bitrate, phát ảnh hoặc chuyển định dạng video sang H.264. Cần bộ mã hóa hoạt động. |

Tùy bản FFmpeg và phần cứng, chế độ tự động có thể thử `h264_nvenc`, `h264_qsv`, `h264_amf`, `h264_mf`, `libx264`, `libopenh264` và `h264_mf_sw`. Nên để `auto` nếu chưa biết máy hỗ trợ bộ mã hóa nào. Độ phân giải, FPS cao hoặc nhiều luồng Transcode làm tăng tải hệ thống.

**Cấu hình gợi ý khi thử nghiệm nhẹ:** Auto, 1280 × 720, 15 FPS, 2000 kbps, encoder `auto`. Nếu muốn phát trực tiếp video H.264 không mã hóa lại, giữ độ phân giải và FPS bằng `0`.

## Xem camera từ máy tính khác

1. Đảm bảo hai máy nằm trên cùng mạng nội bộ tin cậy.
2. Trên máy chạy simulator, mở Command Prompt, gõ `ipconfig` và tìm IPv4 của card mạng đang sử dụng, ví dụ `192.168.1.50`.
3. Bắt đầu phát camera. Trong URL vừa sao chép, thay `127.0.0.1` bằng địa chỉ IPv4 đó; giữ nguyên cổng và tên camera. Ví dụ: `rtsp://192.168.1.50:8556/cam2`.
4. Mở URL trên máy còn lại. Nếu bị chặn, cho phép ứng dụng hoặc cổng RTSP tương ứng trong Windows Firewall trên mạng riêng. Có thể thử RTSP over TCP nếu trình xem hỗ trợ.

Để lưu địa chỉ IP hiển thị lâu dài, đóng ứng dụng, sao lưu `%LOCALAPPDATA%\CameraSimulator\settings.xml`, chỉnh giá trị `<AdvertisedHost>` thành IPv4 mạng LAN, lưu rồi mở lại. Thao tác này chỉ đổi địa chỉ hiển thị trong URL, không đổi địa chỉ bind của server. Phiên bản UI được cung cấp chưa có nút chỉnh host trực tiếp.

> **Bảo mật:** Phiên bản này chưa cấu hình xác thực RTSP. Chỉ sử dụng trên mạng nội bộ tin cậy; không mở cổng ra Internet và không phát dữ liệu nhạy cảm cho thiết bị không đáng tin.

## Xử lý lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| Không mở được ứng dụng / thiếu DLL | Kiểm tra Windows x64, .NET Framework và kết quả build; chạy ứng dụng từ thư mục đầu ra đầy đủ. |
| Không tìm thấy nguồn | Chọn lại video hoặc thư mục tồn tại, kiểm tra quyền đọc và đuôi ảnh hỗ trợ. |
| Port đã được sử dụng | Dừng dịch vụ đang chiếm cổng hoặc đổi Port trong Settings. |
| Direct không phát được | Chuyển Auto hoặc Transcode. Direct cần video H.264 phù hợp, giữ nguyên thông số và có keyframe/parameter set. |
| Lỗi Encoder | Chọn `auto`; thử encoder phần mềm có sẵn hoặc cập nhật driver GPU nếu cần. |
| Không xem được RTSP | Kiểm tra trạng thái phát, IP, port, tên camera và Firewall. Thử VLC trên cùng máy trước. |
| Video giật / CPU cao | Ưu tiên Direct nếu phù hợp; giảm độ phân giải, FPS hoặc số luồng Transcode đồng thời. |
| Start frame / Frame step không có tác dụng | Hai ô này hiện diện trong UI Video nhưng chưa được nối với logic phát RTSP của bản mã nguồn này. |
| Lỗi cấu hình | Đóng ứng dụng, sao lưu XML cấu hình, đổi tên file nếu hỏng rồi mở lại để tạo cấu hình mặc định. Cấu hình tùy chỉnh sẽ bị đặt lại. |
