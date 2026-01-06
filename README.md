# netstatExtended
ENG:
Thank you for downloading!
This program logs local, external, and internal TCP ports, displays their status, and
keeps track of received and sent UDP packets. The "known" ports are a special feature.
Some of them are dangerous, some are not. The program updates service data every 3 seconds, which is the best time.
(YES, I TESTED IT!).

A quick guide to statuses:
CLOSED - Dummy state, no connection exists.
LISTEN - The server is waiting for incoming connection requests.
SYN-SENT - The client has sent a SYN packet and is waiting for a response from the server.
SYN-RECEIVED - The server has received a SYN from the client, sent its own SYN-ACK, and is waiting for an ACK from the client.
ESTABLISHED - The connection is established, data is being transmitted.
FIN-WAIT-1 - The sender closes the connection, sends a FIN, and waits for an ACK.
FIN-WAIT-2 - The sender received an ACK and is waiting for a FIN from the other end.
CLOSE-WAIT - The receiver received a FIN, sent an ACK, and is waiting for a FIN from the sender.
CLOSING - Both ends have simultaneously sent a FIN but have not yet received acknowledgments.
LAST-ACK - The closing recipient (the end that received the FIN) has sent the last ACK and is waiting for a FIN from the other end.
TIME-WAIT - The state after a connection is closed, when packet delivery is still possible to avoid packet confusion.

Color guide:
Established -> Green
CloseWait -> DarkYellow
TimeWait -> Yellow
TimeWait1 -> Yellow
TimeWait2 -> Yellow
Listen -> Cyan
Closed -> Gray
Closing & LastAck -> DarkMagenta

RU:
Спасибо, за скачивание!
Эта программа логирует локальные, внешние и внутренние TCP-порты, отображает их статус и отслеживает полученные и отправленные UDP-пакеты. 
"Известные" порты — это такая фишечка. Я просто записал их в "типа БД". Некоторые из них опасны, некоторые - нет. Программа обновляет данные о службах каждые 3 секунды - это оптимальное время.
(ДА, Я ЭТО ПРОВЕРИЛ!).

Краткое руководство по статусам:
CLOSED — Фиктивное состояние, соединение не существует.
LISTEN — Сервер ожидает входящих запросов на соединение.
SYN-SENT — Клиент отправил SYN-пакет и ждёт ответа от сервера.
SYN-RECEIVED — Сервер получил SYN от клиента, отправил свой SYN-ACK и ждёт ACK от клиента.
ESTABLISHED — Соединение установлено, идёт передача данных.
FIN-WAIT-1 — Инициатор закрывает соединение, отправляет FIN и ждёт ACK.
FIN-WAIT-2 — Инициатор получил ACK и ждёт FIN от другой стороны.
CLOSE-WAIT — Получатель получил FIN, отправил ACK и ждёт FIN от отправителя.
CLOSING — Обе стороны одновременно отправили FIN, но ещё не получили подтверждения.
LAST-ACK — Закрывающийся получатель (сторона, получившая FIN) отправил последний ACK и ждёт FIN от другой стороны.
TIME-WAIT — Состояние после закрытия соединения, когда доставка пакетов ещё возможна, чтобы избежать путаницы.

Цветовая схема:
ESTABLISHED -> Зелёный
CLOSE-WAIT -> Тёмно-жёлтый
TIME-WAIT -> Жёлтый
TIME-WAIT-1 -> Жёлтый
TIME-WAIT-2 -> Жёлтый
LISTEN -> Бирюзовый (Циановый)
CLOSED -> Серый
CLOSING & LAST-ACK -> Тёмно-пурпурный
