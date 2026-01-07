(function () {

    var state = {
        plateKey: '',
        items: []
    };

    /* =========================
       基础工具
    ========================= */

    function setLoading(isLoading) {
        $('#btnDingpanSearch').prop('disabled', isLoading);
        $('#btnDingpanDownload').prop('disabled', isLoading || state.items.length === 0);

        if (isLoading) {
            layer.load(1, { shade: [0.1, '#fff'] });
        } else {
            layer.closeAll('loading');
        }
    }

    function escapeHtml(text) {
        if (!text) return '';
        return String(text).replace(/[&<>"']/g, function (m) {
            return {
                '&': '&amp;',
                '<': '&lt;',
                '>': '&gt;',
                '"': '&quot;',
                "'": '&#039;'
            }[m];
        });
    }

    function isImageByName(fileName) {
        return /\.(jpg|jpeg|png|gif|bmp)$/i.test(fileName || '');
    }

    /* =========================
       渲染列表
    ========================= */

    function render(items) {
        state.items = items || [];
        $('#btnDingpanDownload').prop('disabled', state.items.length === 0);

        if (!state.items.length) {
            $('#dingpanTableWrapper').hide();
            $('#dingpanEmpty').text('未查询到数据').show();
            return;
        }

        var rows = state.items.map(function (item, idx) {
            var isImg = isImageByName(item.fileName);

            var thumbHtml = isImg
                ? '<img class="dp-thumb js-preview" ' +
                'data-url="' + escapeHtml(item.url) + '" ' +
                'data-name="' + escapeHtml(item.fileName) + '" ' +
                'src="' + escapeHtml(item.url) + '" />'
                : '<span class="label label-default">文件</span>';

            var previewBtn = isImg
                ? '<button type="button" class="btn btn-primary btn-sm js-preview" ' +
                'data-url="' + escapeHtml(item.url) + '" ' +
                'data-name="' + escapeHtml(item.fileName) + '" ' +
                'style="margin-right:5px;">预览</button>'
                : '';

            var downloadBtn =
                '<button type="button" class="btn btn-primary btn-sm js-download" ' +
                'data-url="' + escapeHtml(item.url) + '" ' +
                'data-name="' + escapeHtml(item.fileName) + '">下载</button>';

            return (
                '<tr>' +
                '<td>' + (idx + 1) + '</td>' +
                '<td>' + thumbHtml + '</td>' +
                '<td>' + escapeHtml(item.fileName) + '</td>' +
                '<td>' + previewBtn + downloadBtn + '</td>' +
                '</tr>'
            );
        }).join('');

        $('#dingpanTbody').html(rows);
        $('#dingpanEmpty').hide();
        $('#dingpanTableWrapper').show();
    }

    /* =========================
       查询
    ========================= */

    function doQuery() {
        var plateKey = $('#plateKeyInput').val().trim();
        if (!plateKey) {
            layer.msg('请输入车牌号');
            return;
        }

        setLoading(true);

        $.ajax({
            url: '/CarDataLibrary/QueryDingpanFiles',
            type: 'GET',
            data: { plateKey: plateKey },
            success: function (resp) {
                if (!resp || resp.success !== true) {
                    layer.msg((resp && resp.message) || '查询失败');
                    render([]);
                    return;
                }

                state.plateKey = (resp.data && resp.data.plateKey) || plateKey;
                render((resp.data && resp.data.items) || []);
            },
            error: function () {
                layer.msg('网络异常，查询失败');
                render([]);
            },
            complete: function () {
                setLoading(false);
            }
        });
    }

    /* =========================
       下载
    ========================= */

    function downloadAll() {
        if (!state.items.length) {
            layer.msg('请先查询并确认有可下载的文件');
            return;
        }

        window.open(
            '/CarDataLibrary/DownloadDingpanZip?plateKey=' +
            encodeURIComponent(state.plateKey || ''),
            '_blank'
        );
    }

    function downloadSingle(url, fileName) {
        var a = document.createElement('a');
        a.href = url;
        a.download = fileName || '';
        a.target = '_blank';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
    }

    /* =========================
       事件绑定
    ========================= */

    $(function () {
        $('#btnDingpanSearch').on('click', doQuery);
        $('#btnDingpanDownload').on('click', downloadAll);

        $('#plateKeyInput').on('keypress', function (e) {
            if (e.which === 13) doQuery();
        });

        $(document).on('click', '#dingpanTbody .js-preview', function (e) {
            e.preventDefault();
            FilePreviewer.preview(
                $(this).data('url'),
                $(this).data('name')
            );
        });

        $(document).on('click', '#dingpanTbody .js-download', function (e) {
            e.preventDefault();
            downloadSingle(
                $(this).data('url'),
                $(this).data('name')
            );
        });
    });

})();
