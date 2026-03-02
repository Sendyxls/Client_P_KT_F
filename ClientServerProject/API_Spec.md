<h1 data-end="258" data-start="201">Технический отчёт по клиент‑серверному взаимодействию</h1>
<h2 data-end="290" data-start="260">1. Краткое описание проекта</h2>
<p data-end="443" data-start="292">
    Проект реализует простое клиент-серверное взаимодействие на <strong data-end="379" data-start="352">C# (.NET Framework 4.8)</strong> с использованием протокола <strong data-end="414" data-start="407">TCP</strong> и формата данных <strong data-end="440" data-start="432">JSON</strong>.</p>
<ul data-end="776" data-start="445">
    <li data-end="538" data-start="445">
        <p data-end="538" data-start="447">
            <strong data-end="457" data-start="447">Клиент</strong>: Отправляет сообщения серверу в виде JSON-объектов с полями <code data-end="526" data-start="518">Action</code> и <code data-end="535" data-start="529">Data</code>.</p>
    </li>
    <li data-end="672" data-start="539">
        <p data-end="672" data-start="541">
            <strong data-end="551" data-start="541">Сервер</strong>: Принимает сообщения, обрабатывает их и возвращает JSON-ответ с полями <code data-end="631" data-start="623">Status</code>, <code data-end="642" data-start="633">Message</code> и, при ошибке, <code data-end="669" data-start="658">ErrorCode</code>.</p>
    </li>
    <li data-end="776" data-start="673">
        <p data-end="776" data-start="675">
            <strong data-end="695" data-start="675">Обработка ошибок</strong>: Таймаут соединения (100), сервер недоступен (101), некорректные данные (102).</p>
    </li>
</ul>
<p data-end="881" data-start="778">
    Цель: продемонстрировать понимание принципов клиент-серверной архитектуры и обработку сетевых ошибок.</p>
<hr data-end="886" data-start="883" />
<h2 data-end="916" data-start="888">2. Архитектура (Mind Map)</h2>
<ul data-end="1059" data-start="918">
    <li data-end="943" data-start="918">
        <p data-end="943" data-start="920">
            Клиент → TCP → Сервер</p>
    </li>
    <li data-end="967" data-start="944">
        <p data-end="967" data-start="946">
            Формат данных: JSON</p>
    </li>
    <li data-end="1059" data-start="968">
        <p data-end="998" data-start="970">
            Потенциальные узкие места:</p>
        <ul data-end="1059" data-start="1001">
            <li data-end="1022" data-start="1001">
                <p data-end="1022" data-start="1003">
                    Сервер перегружен</p>
            </li>
            <li data-end="1059" data-start="1025">
                <p data-end="1059" data-start="1027">
                    Некорректные или пустые данные</p>
            </li>
        </ul>
    </li>
</ul>
<hr data-end="1111" data-start="1108" />
<h2 data-end="1145" data-start="1113">3. Спецификация API/Протокола</h2>
<p data-end="1187" data-start="1147">
    <strong data-end="1186" data-start="1147">Сообщение клиента (<code data-end="1183" data-start="1168">ClientMessage</code>)</strong>:</p>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-json"><span><span class="hljs-punctuation">{</span> <span class="hljs-attr">
        <br />
&nbsp;&quot;Action&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-string">&quot;send_message&quot;</span><span class="hljs-punctuation">,<br />
        </span>&nbsp;<span class="hljs-attr">&quot;Data&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-string">&quot;Привет&quot;</span> <span class="hljs-punctuation">
        <br />
        }</span> </span></code>
    </div>
</div>
<pre></pre>
<p data-end="1293" data-start="1253">
    <strong data-end="1292" data-start="1253">Сообщение сервера (<code data-end="1289" data-start="1274">ServerMessage</code>)</strong>:</p>
<p data-end="1301" data-start="1295">
    Успех:</p>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-json"><span><span class="hljs-punctuation">{</span> <span class="hljs-attr">
        <br />
&nbsp;&quot;Status&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-string">&quot;success&quot;</span><span class="hljs-punctuation">,<br />
        </span>&nbsp;<span class="hljs-attr">&quot;Message&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-string">&quot;Сервер получил: Привет&quot;</span> <span class="hljs-punctuation">
        <br />
        }</span></span></code></div>
</div>
<p data-end="1388" data-start="1381">
    Ошибка:</p>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-json"><span><span class="hljs-punctuation">{<br />
        </span>&nbsp;<span class="hljs-attr">&quot;Status&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-string">&quot;error&quot;</span><span class="hljs-punctuation">,<br />
        </span>&nbsp;<span class="hljs-attr">&quot;Message&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-string">&quot;Некорректные данные&quot;</span><span class="hljs-punctuation">,<br />
        </span>&nbsp;<span class="hljs-attr">&quot;ErrorCode&quot;</span><span class="hljs-punctuation">:</span> <span class="hljs-number">102</span> <span class="hljs-punctuation">
        <br />
        }</span> </span></code>
    </div>
</div>
<p data-end="1499" data-start="1483">
    <strong data-end="1499" data-start="1483">Коды ошибок:</strong></p>
<div class="TyagGW_tableContainer">
    <div class="group TyagGW_tableWrapper flex flex-col-reverse w-fit" tabindex="-1">
        <table class="w-fit min-w-(--thread-content-width)" data-end="1630" data-start="1501">
            <thead data-end="1520" data-start="1501">
                <tr data-end="1520" data-start="1501">
                    <th class="" data-col-size="sm" data-end="1508" data-start="1501">Код</th>
                    <th class="" data-col-size="sm" data-end="1520" data-start="1508">Описание</th>
                </tr>
            </thead>
            <tbody data-end="1630" data-start="1541">
                <tr data-end="1570" data-start="1541">
                    <td data-col-size="sm" data-end="1548" data-start="1541">100</td>
                    <td data-col-size="sm" data-end="1570" data-start="1548">Таймаут соединения</td>
                </tr>
                <tr data-end="1599" data-start="1571">
                    <td data-col-size="sm" data-end="1578" data-start="1571">101</td>
                    <td data-col-size="sm" data-end="1599" data-start="1578">Сервер недоступен</td>
                </tr>
                <tr data-end="1630" data-start="1600">
                    <td data-col-size="sm" data-end="1607" data-start="1600">102</td>
                    <td data-col-size="sm" data-end="1630" data-start="1607">Некорректные данные</td>
                </tr>
            </tbody>
        </table>
    </div>
</div>
<p data-end="1660" data-start="1632">
    <strong data-end="1660" data-start="1632">Сценарий взаимодействия:</strong></p>
<ol data-end="1838" data-start="1662">
    <li data-end="1697" data-start="1662">
        <p data-end="1697" data-start="1665">
            Клиент подключается к серверу.</p>
    </li>
    <li data-end="1736" data-start="1698">
        <p data-end="1736" data-start="1701">
            Клиент отправляет JSON-сообщение.</p>
    </li>
    <li data-end="1786" data-start="1737">
        <p data-end="1786" data-start="1740">
            Сервер обрабатывает и возвращает JSON-ответ.</p>
    </li>
    <li data-end="1838" data-start="1787">
        <p data-end="1838" data-start="1790">
            Клиент десериализует JSON и выводит результат.</p>
    </li>
</ol>
<hr data-end="1843" data-start="1840" />
<h2 data-end="1881" data-start="1845">4. Примеры ключевых участков кода</h2>
<p data-end="1942" data-start="1883">
    <strong data-end="1942" data-start="1883">Инициализация соединения и отправка сообщения (клиент):</strong></p>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-csharp"><span><span class="hljs-keyword">using</span> (TcpClient client = <span class="hljs-keyword">new</span> TcpClient())
        <br />
        { <span class="hljs-keyword">
        <br />
&nbsp;await</span> client.ConnectAsync(serverIP, serverPort);<br />
&nbsp;NetworkStream stream = client.GetStream();<br />
        <br />
&nbsp;<span class="hljs-keyword">var</span> clientMessage = <span class="hljs-keyword">new</span> ClientMessage
        <br />
        { <br />
&nbsp;Action = <span class="hljs-string">&quot;send_message&quot;</span>,<br />
&nbsp;Data = message
        <br />
        };<br />
&nbsp;<span class="hljs-built_in">string</span> jsonMessage = JsonConvert.SerializeObject(clientMessage);<br />
&nbsp;<span class="hljs-built_in">byte</span>[] data = Encoding.UTF8.GetBytes(jsonMessage);<br />
&nbsp;<span class="hljs-keyword">await</span> stream.WriteAsync(data, <span class="hljs-number">0</span>, data.Length);
        <br />
&nbsp;<span class="hljs-built_in"><br />
&nbsp;byte</span>[] buffer = <span class="hljs-keyword">new</span> <span class="hljs-built_in">byte</span>[<span class="hljs-number">1024</span>];<br />
&nbsp;<span class="hljs-built_in">int</span> bytesRead = <span class="hljs-keyword">await</span> stream.ReadAsync(buffer, <span class="hljs-number">0</span>, buffer.Length);<br />
&nbsp;<span class="hljs-keyword">var</span> response = JsonConvert.DeserializeObject&lt;ServerMessage&gt;( Encoding.UTF8.GetString(buffer, <span class="hljs-number">0</span>, bytesRead)); } </span></code>
    </div>
</div>
<p data-end="2663" data-start="2642">
    <strong data-end="2663" data-start="2642">Обработка ошибок:</strong></p>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-csharp"><span><span class="hljs-keyword">catch</span> (SocketException) { Console.WriteLine(<span class="hljs-string">&quot;Ошибка 101: Сервер недоступен&quot;</span>); } <span class="hljs-keyword">catch</span> (TaskCanceledException) { Console.WriteLine(<span class="hljs-string">&quot;Ошибка 100: Таймаут соединения&quot;</span>); } <span class="hljs-keyword">catch</span> (Exception ex) { Console.WriteLine(<span class="hljs-string">$&quot;Неожиданная ошибка: <span class="hljs-subst">{ex.Message}</span></span>&quot;); } </span></code>
    </div>
</div>
<hr data-end="2943" data-start="2940" />
<h2 data-end="2963" data-start="2945">5. Тестирование</h2>
<p data-end="2989" data-start="2965">
    <strong data-end="2989" data-start="2965">Юнит-тесты (MSTest):</strong></p>
<ol data-end="3031" data-start="2991">
    <li data-end="3031" data-start="2991">
        <p data-end="3031" data-start="2994">
            Проверка сериализации клиента в JSON:</p>
    </li>
</ol>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-csharp"><span>Assert.IsTrue(json.Contains(<span class="hljs-string">&quot;Тест&quot;</span>));</span></code></div>
</div>
<ol data-end="3168" data-start="3086" start="2">
    <li data-end="3168" data-start="3086">
        <p data-end="3168" data-start="3089">
            Проверка десериализации ответа сервера и корректного распознавания кода ошибки:</p>
    </li>
</ol>
<div class="contain-inline-size rounded-2xl corner-superellipse/1.1 relative bg-token-sidebar-surface-primary">
    <div class="overflow-y-auto p-4" dir="ltr">
        <code class="whitespace-pre! language-csharp"><span>Assert.AreEqual(<span class="hljs-string">&quot;error&quot;</span>, response.Status); Assert.AreEqual(<span class="hljs-number">102</span>, response.ErrorCode); </span></code>
    </div>
</div>
<p data-end="3297" data-start="3270">
    <strong data-end="3295" data-start="3270">Интеграционные тесты:</strong></p>
<ul data-end="3479" data-start="3298">
    <li data-end="3479" data-start="3298">
        <p data-end="3380" data-start="3300">
            Можно описать сценарий словами или приложить скриншоты работы клиента ↔ сервера:</p>
        <ul data-end="3479" data-start="3383">
            <li data-end="3412" data-start="3383">
                <p data-end="3412" data-start="3385">
                    Ввод сообщения на клиенте</p>
            </li>
            <li data-end="3439" data-start="3415">
                <p data-end="3439" data-start="3417">
                    Сервер отвечает JSON</p>
            </li>
            <li data-end="3479" data-start="3442">
                <p data-end="3479" data-start="3444">
                    Клиент корректно отображает ответ</p>
            </li>
        </ul>
    </li>
</ul>
<hr data-end="3484" data-start="3481" />
<h2 data-end="3498" data-start="3486">6. Выводы</h2>
<ul data-end="3954" data-start="3500">
    <li data-end="3594" data-start="3500">
        <p data-end="3594" data-start="3502">
            Проект демонстрирует базовое клиент-серверное взаимодействие на TCP с использованием JSON.</p>
    </li>
    <li data-end="3690" data-start="3595">
        <p data-end="3690" data-start="3597">
            Реализована обработка сетевых ошибок (таймаут, недоступность сервера, некорректные данные).</p>
    </li>
    <li data-end="3769" data-start="3691">
        <p data-end="3769" data-start="3693">
            Юнит-тесты проверяют корректность сериализации и десериализации сообщений.</p>
    </li>
    <li data-end="3954" data-start="3770">
        <p data-end="3809" data-start="3772">
            Для улучшения проекта можно добавить:</p>
        <ul data-end="3954" data-start="3812">
            <li data-end="3858" data-start="3812">
                <p data-end="3858" data-start="3814">
                    Поддержку нескольких клиентов одновременно</p>
            </li>
            <li data-end="3885" data-start="3861">
                <p data-end="3885" data-start="3863">
                    Логирование запросов</p>
            </li>
            <li data-end="3954" data-start="3888">
                <p data-end="3954" data-start="3890">
                    Реальный интеграционный тест с автоматической проверкой ответа</p>
            </li>
        </ul>
    </li>
</ul>
