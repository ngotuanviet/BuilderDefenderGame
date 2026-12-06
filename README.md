# Builder Defender

**Xây dựng căn cứ · Khai thác tài nguyên · Phòng thủ theo từng đợt**

Builder Defender là game chiến thuật 2D được phát triển bằng Unity và C#. Người chơi xây dựng hệ thống khai thác tài nguyên, bố trí tháp phòng thủ và bảo vệ trụ sở chính (HQ) trước những đợt kẻ địch ngày càng đông. Mục tiêu là giữ căn cứ tồn tại qua càng nhiều đợt tấn công càng tốt.

## Giao diện game

### Menu chính

Màn hình bắt đầu với nút **PLAY** để vào game và **QUIT** để thoát ứng dụng.

![Menu chính của Builder Defender](docs/images/main-menu.png)

### Màn chơi

Giao diện gồm bản đồ, HQ, thanh chọn công trình, số lượng tài nguyên, thông tin đợt tấn công và bản đồ nhỏ (minimap).

![Màn chơi với HQ, thanh xây dựng, tài nguyên và minimap](docs/images/gameplay.png)

### Cài đặt

Điều chỉnh âm lượng hiệu ứng, âm nhạc và bật/tắt di chuyển camera khi đưa chuột ra mép màn hình. Game tạm dừng khi mở bảng cài đặt.

![Bảng cài đặt âm thanh, âm nhạc và di chuyển camera](docs/images/options.png)

### Game Over

Hiển thị số đợt tấn công đã trải qua cùng nút **RETRY** để bắt đầu lại.

![Giao diện Game Over và nút chơi lại](docs/images/game-over.png)

Các ảnh trên được chụp trực tiếp từ giao diện game trong Unity.

## Tính năng

- **Xây dựng căn cứ:** chọn loại công trình, xem hình xem trước tại con trỏ và đặt công trình ở vị trí phù hợp.
- **Khai thác tài nguyên:** thu thập gỗ, đá và vàng; hiệu suất khai thác phụ thuộc vào nguồn tài nguyên xung quanh.
- **Thi công theo thời gian:** mỗi loại công trình có chi phí và thời gian xây dựng riêng.
- **Phòng thủ tự động:** tháp tìm mục tiêu trong tầm và bắn tên vào kẻ địch.
- **Kẻ địch theo đợt:** có 90 giây chuẩn bị đầu trận; số địch tăng theo từng đợt: **5 → 10 → 15 → 20 → …**. Chỉ khi hết địch của đợt hiện tại, thời gian nghỉ 40 giây mới bắt đầu đếm để chuẩn bị cho đợt tiếp theo.
- **Quản lý công trình:** theo dõi máu, sửa chữa bằng vàng hoặc phá dỡ để thu hồi một phần tài nguyên.
- **Quan sát bản đồ:** di chuyển camera, phóng to/thu nhỏ và theo dõi minimap.
- **Âm thanh và hiệu ứng:** nhạc nền, âm thanh xây dựng/chiến đấu và hiệu ứng khi công trình hoặc kẻ địch bị phá hủy.

## Cách chơi

1. Chọn **PLAY** ở menu chính.
2. Quan sát HQ, nguồn tài nguyên và hướng xuất hiện của đợt tấn công tiếp theo.
3. Xây công trình khai thác gần nguồn tài nguyên tương ứng để tăng thu nhập.
4. Dùng tài nguyên xây tháp, mở rộng căn cứ và sửa chữa công trình bị hư hại.
5. Bảo vệ HQ qua các đợt tấn công. Khi HQ bị phá hủy, màn hình **Game Over** xuất hiện.

Trong 90 giây đầu, hãy ưu tiên xây thêm máy khai thác gỗ, sau đó phát triển nguồn đá và bố trí tháp. Mỗi kẻ địch trong một đợt xuất hiện cách nhau khoảng 1,5–2,5 giây để tránh dồn toàn bộ lực lượng cùng lúc.

Các thông số chuẩn bị, số lượng địch và khoảng cách giữa các lần sinh địch có thể chỉnh trong Inspector của **EnemyWaveManager**.

### Bố trí bản đồ

![Toàn cảnh bản đồ với HQ, các cụm tài nguyên và bốn hướng tấn công](docs/images/map-overview.png)

- HQ nằm ở trung tâm, có nguồn gỗ gần để khởi đầu và khoảng trống xung quanh để xây dựng.
- Hai cụm gỗ và hai cụm đá gần căn cứ có chỗ trống ở giữa để đặt máy khai thác; các cụm còn lại dành cho mở rộng.
- Các mỏ vàng nằm xa trung tâm hơn để khuyến khích mở rộng căn cứ.
- Hai tuyến đường đất giao nhau tại HQ giúp nhận biết bốn hướng tấn công. Các vòng đánh dấu gợi ý vị trí đặt tháp; vẫn có thể xây ở mọi vị trí hợp lệ khác.
- Địch xuất hiện ở bốn hướng ngoài rìa, cách xa khu khởi đầu và các cụm tài nguyên.

Có thể bố trí lại bằng **Tools → Builder Defender → Arrange Balanced Map** trong Unity Editor khi mở `GameScene`. Công cụ lưu bản sao scene đang mở trước khi sắp xếp, giữ nguyên số lượng tài nguyên và hỗ trợ Undo.

### Các công trình

| Công trình | Vai trò |
| --- | --- |
| HQ | Trụ sở chính cần bảo vệ; bị phá hủy sẽ kết thúc lượt chơi. |
| Wood Harvester | Khai thác gỗ từ cây xung quanh. |
| Store Harvester | Khai thác đá từ các mỏ đá xung quanh. |
| Gold Harvester | Khai thác vàng từ các mỏ vàng xung quanh. |
| Tower | Tự động tấn công kẻ địch trong phạm vi hoạt động. |

Khi xây dựng, cần đủ tài nguyên, vị trí trống và ở gần một công trình đã có. Các công trình cùng loại cũng cần có khoảng cách phù hợp. Di chuột lên biểu tượng công trình để xem tên và chi phí.

### Điều khiển

| Thao tác | Điều khiển |
| --- | --- |
| Di chuyển camera | `W`, `A`, `S`, `D` hoặc các phím mũi tên |
| Di chuyển camera bằng chuột | Đưa chuột ra mép màn hình khi bật **Edge Scrolling** |
| Phóng to / thu nhỏ | Con lăn chuột |
| Chọn công trình | Nhấn chuột trái vào biểu tượng trên thanh xây dựng |
| Đặt công trình | Nhấn chuột trái lên vị trí hợp lệ trên bản đồ |
| Bỏ chọn loại công trình | Nhấn biểu tượng con trỏ trên thanh xây dựng |
| Phá dỡ công trình | Di chuột lên công trình rồi nhấn nút phá dỡ xuất hiện |
| Sửa chữa | Nhấn nút sửa chữa khi công trình bị hư hại và có đủ vàng |
| Mở / đóng cài đặt | Nhấn biểu tượng bánh răng |

## Công nghệ

| Thành phần | Công nghệ / phiên bản |
| --- | --- |
| Engine | Unity 6 — **6000.0.60f1** |
| Ngôn ngữ | C# |
| Đồ họa | 2D, Universal Render Pipeline **17.0.4** |
| Camera | Cinemachine **3.1.5** |
| Giao diện | Unity UI (uGUI), TextMesh Pro |
| Dữ liệu game | ScriptableObject cho loại công trình và tài nguyên |
| Vật lý | Unity Physics 2D |

## Mở và chạy dự án

### Yêu cầu

- Unity Hub.
- Unity Editor **6000.0.60f1**, đúng phiên bản trong [`ProjectSettings/ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt).
- Module hỗ trợ build cho nền tảng muốn xuất bản, nếu cần tạo bản chạy độc lập.

### Chạy trong Unity Editor

1. Tải mã nguồn hoặc clone repository về máy.
2. Trong Unity Hub, chọn **Add → Add project from disk** và trỏ tới thư mục chứa `Assets`, `Packages`, `ProjectSettings`.
3. Mở dự án bằng Unity **6000.0.60f1** và chờ Unity import tài nguyên, khôi phục các package.
4. Mở scene [`Assets/Scenes/MainMenuScreen.unity`](Assets/Scenes/MainMenuScreen.unity).
5. Nhấn **Play** trong Unity Editor, sau đó chọn **PLAY** trong game.

Có thể mở trực tiếp [`Assets/Scenes/GameScene.unity`](Assets/Scenes/GameScene.unity) để thử màn chơi.

### Tạo bản build

1. Mở **File → Build Profiles**.
2. Chọn nền tảng cần build và cài module tương ứng nếu Unity yêu cầu.
3. Kiểm tra danh sách scene theo thứ tự:
   - `Assets/Scenes/MainMenuScreen.unity`
   - `Assets/Scenes/GameScene.unity`
4. Chọn **Build** hoặc **Build And Run**, rồi lưu kết quả vào thư mục `Builds/`.

### Lưu ý về nút về menu

Trong mã nguồn hiện tại, [`GameSceneManager.cs`](Assets/Scripts/GameSceneManager.cs) sử dụng tên `MainMenuScene`, trong khi scene menu thực tế là `MainMenuScreen`. Cần đồng bộ tên này để nút **MAIN MENU** ở bảng cài đặt và màn Game Over tải đúng menu.

## Cấu trúc dự án

```text
BuilderDefenderGame/
├── Assets/
│   ├── Animations/          # Animation
│   ├── Editor/              # Công cụ bố trí bản đồ
│   ├── Materials/           # Material
│   ├── Particles/           # Hiệu ứng hạt
│   ├── Prefabs/             # Prefab công trình, kẻ địch và UI
│   ├── Scenes/              # Menu chính và màn chơi
│   ├── ScriptableObjects/   # Dữ liệu công trình và tài nguyên
│   ├── Scripts/             # Mã nguồn C#
│   ├── Sounds/              # Nhạc và hiệu ứng âm thanh
│   └── Textures/            # Hình ảnh và sprite
├── Packages/               # Khai báo package Unity
├── ProjectSettings/        # Cấu hình dự án
├── docs/
│   └── images/             # Ảnh giao diện dùng trong README
└── README.md
```

### Các script chính

| Script | Chức năng |
| --- | --- |
| [`BuildingManager.cs`](Assets/Scripts/BuildingManager.cs) | Chọn loại công trình, kiểm tra vị trí và chi phí xây dựng. |
| [`BuildingConstruction.cs`](Assets/Scripts/BuildingConstruction.cs) | Quản lý tiến độ thi công. |
| [`ResourceManager.cs`](Assets/Scripts/ResourceManager.cs) | Quản lý số lượng và chi tiêu tài nguyên. |
| [`ResourceGeneration.cs`](Assets/Scripts/ResourceGeneration.cs) | Sinh tài nguyên dựa trên các nguồn ở gần. |
| [`EnemyWaveManager.cs`](Assets/Scripts/EnemyWaveManager.cs) | Điều phối đợt tấn công và vị trí sinh kẻ địch. |
| [`Tower.cs`](Assets/Scripts/Tower.cs) | Tìm mục tiêu và bắn đạn. |
| [`CameraHandler.cs`](Assets/Scripts/CameraHandler.cs) | Di chuyển, zoom và di chuyển camera ở mép màn hình. |
| [`OptionsUI.cs`](Assets/Scripts/OptionsUI.cs) | Hiển thị cài đặt và tạm dừng game. |
| [`GameOverUI.cs`](Assets/Scripts/GameOverUI.cs) | Hiển thị kết quả và cho phép chơi lại. |

## Lưu mã nguồn trên GitHub

Giữ lại `Assets/` cùng các file `.meta`, `Packages/`, `ProjectSettings/`, `README.md` và `docs/images/` để người khác có thể mở dự án và xem đầy đủ ảnh giao diện.

Dùng `.gitignore` dành cho Unity để bỏ qua các thư mục được tạo tự động như `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` và các thư mục chứa bản build.
