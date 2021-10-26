define(["app", "js/InstallAddDetails/InstallAddDetailsView", "jquery", "/js/plugins/webuploader/webuploader.min.js"], function (app, InstallAddDetailsView, $, webuploader) {

    var $$ = Dom7;
    var GetInstallid = "";
    //定义点击按钮
    var bindings = [
        //左上角返回安装列表按钮
        {
            element: '.back_List',
            event: 'click',
            handler: BackToList
        },
        //项目负责人结单按钮
        {
            element: '.Install-over-link',
            event: 'click',
            handler: saveOverInstall
        },
        {
            //Add按钮
            element: '.Install-save-link',
            event: 'click',
            handler: saveInstall
        },
        //常规配件
        {
            element: '.Add_CGPJ',
            event: 'click',
            handler: GetCGPJ
        },
        //摄像头配件
        {
            element: '.Add_SXTPJ',
            event: 'click',
            handler: GetSXTPJ
        },
        //存储配件
        {
            element: '.Add_CCPJ',
            event: 'click',
            handler: GetCCPJ
        },
        //技服人员加载按钮
        {
            element: '.Add_AZRY',
            event: 'click',
            handler: GetAZR
        },
    ];

    //初始化
    function init(query) {
        console.log("进入新建安装");
        console.log("接收传值主表id:" + query.InstallID);
        console.log("用户名id:" + app.user.id);
        GetInstallid = query.InstallID;

        var Getxmfzr = GetXMPerson();
        var Getwhqy = GetWHArea();
        var Getwskyy = GetUncollectedReason();
        InstallAddDetailsView.render({
            //model: JSON.parse(CKSIMInfo),//表单显示数据
            XMPerson: JSON.parse(Getxmfzr),//项目负责人
            InstallLevelRegion: JSON.parse(Getwhqy),//安装区域
            UncollectedReason: JSON.parse(Getwskyy),//未收款原因
            installID: query.InstallID,//主表id
            userId: app.user.id,
            bindings: bindings,//调用点击事件
        });


        var shebei = GetSB();
        var sfskld = SFSKLD();

        //“是否收款”下拉框的触发事件
        $(".smart-select-init_").on('smartselect:close', function () {
            var smartSelect = app.f7.smartSelect.get('.smart-select-init_');
            console.log("触发是否收款：" + smartSelect.getValue());
            //判断联动显示
            if (smartSelect.getValue() == "是") {

                $("#Money").css('display', '');
                $("#UncollectedYY").css('display', 'none');

            } else if (smartSelect.getValue() == "否") {
                $("#Money").css('display', 'none');
                $("#UncollectedYY").css('display', '');
            }

        });
        uploadImg();
        uploadImght();
    }

    var numCGPJ = 0;
    var numSXTPJ = 0;
    var numCCPJ = 0;
    var numAZR = 0;

    var Installlevel = "";//安装等级
    var InstallTime = "";//安装时间

    function uploadImg() {
        var pickIdName = "#picker";
        var $gallery = $("#gallery"),
            $galleryImg = $("#galleryImg");
        //添加图片
        var thumbnailWidth = 180;   //缩略图高度和宽度 （单位是像素），当宽高度是0~1的时候，是按照百分比计算，具体可以看api文档
        var thumbnailHeight = 120;
        var uploader = webuploader.create({
            // 选完文件后，是否自动上传。
            auto: true,
            // swf文件路径
            swf: 'Uploader.swf',
            // 文件接收服务端。
            server: app.postUrl + 'Home/OnPostUpload',
            // 选择文件的按钮。可选。
            // 内部根据当前运行是创建，可能是input元素，也可能是flash.
            pick: {
                id: pickIdName,
                multiple: true   //禁止多选改为false，
            },
            // 只允许选择图片文件。
            accept: {
                title: 'Images',
                extensions: 'gif,jpg,jpeg,bmp,png',
                mimeTypes: 'image/*'
            },
            // 上传时需要带的参数
            formData: {
            },
            //可重复上传图片，默认为false，设置为true则可重复上传
            duplicate: false,
            method: 'POST'
        });

        // 当有文件添加进来的时候
        uploader.on('beforeFileQueued', function () {
            if ($('#picker').siblings().length >= 6) {
                alert('最多只能上传6张图片');
                return false;
            }
        });
        uploader.on('fileQueued', function (file) {  // webuploader事件.当选择文件后，文件被加载到文件队列中，触发该事件。等效于 uploader.onFileueued = function(file){...} ，类似js的事件定义。
            // 创建缩略图
            // 如果为非图片文件，可以不用调用此方法。
            // thumbnailWidth x thumbnailHeight
        });
        //上传进度
        uploader.on('uploadProgress', function (file, percentage) {
            var $li = $('#' + file.id),
                $percent = $li.find('.progress .progress-bar');
            $li.find('.progress-wrap').show();
            // 避免重复创建
            if (!$percent.length) {
                $percent = $('<div class="progress-wrap"><div class="progress">' +
                    '<div class="progress-bar"></div>' +
                    '</div></div>').appendTo($li).find('.progress-bar');
                $li.find('.progress').show();
            }
            $percent.css('width', percentage * 100 + '%');
        });
        var arr = []; //定义全局数组
        // 文件上传成功，给item添加成功class, 用样式标记上传成功。
        uploader.on('uploadSuccess', function (file, response) {
            console.log(file);
            console.log(response);
            //上传成功后的操作,response为接口返回的数据
            var obj = JSON.parse(response._raw);
            var imgurl = obj[0].url; //上传图片的路径
            console.log(imgurl);
            var $li = $(
                '<div class="item showImg" id="' + file.id + '" imgurl="' + imgurl + '">' +
                '</div>'
            );
            uploader.makeThumb(file, function (error, src) {
                $li.css('background-image', 'url("' + imgurl + '")');

            }, thumbnailWidth, thumbnailHeight);
            $('.upload-container').append($li);
            $li.on("click", function () {
                index = $li.index();
                $galleryImg.attr("style", "background-image:url('" + imgurl + "')");
                $gallery.fadeIn(100);
            });
            $("#Enclosure").each(function () {  //使用foreach 循环 地址
                arr.push(imgurl);   //地址追加进数组
            });
            $("#Enclosure").val(arr); //将地址写入到form表单
            var reg = new RegExp(',', "g");
            $("#Enclosure").val($("#Enclosure").val().replace(reg, "|"));
            console.log($("#Enclosure").val());
            console.log($("#Enclosure").val().replace(reg, "|"));
            console.log(arr);
        });

        var index; //用于确定点击到第几张图片
        var imgurl;  //用于确定该点击图片的id，用于后面的文件删除
        //点击图片的时候弹出删除框，也可以不删除，点击随便一处不是删除的图标即可
        $(".upload-container").on("click", ".showImg", function () {
            index = $(this).index();
            imgurl = $(this).attr("imgurl");
            $galleryImg.attr("style", this.getAttribute("style"));
            $gallery.fadeIn(100);
        });

        //没有点击删除图标的时候，关闭框
        $gallery.on("click", function () {
            $gallery.fadeOut(100);
        });
        //删除图片
        $(".weui-gallery__del").click(function () {
            console.log(imgurl);
            //删除该图片的节点
            $(".upload-container").find(".item").eq(index).remove();
            //遍历ele数组，删除该点击的图片文件
            for (var i in arr) {
                console.log(arr[i]);
                //用刚刚获取到的li标签的id去判断
                if (arr[i] == imgurl) {
                    arr.splice(i, 1);
                }
            }
            $("#Enclosure").val(arr); //将地址写入到form表单
            console.log(arr);

        });
        uploader.on('uploadError', function (file) {
            //上传成功后的操作
            $('#' + file.id).append('<div class="warn-wrap">' +
                '<span class="warn-icon"></span>' +
                '<p>上传失败</p>' +
                '</div>').find('.progress-wrap').remove();
        });
    }

    
    //加载项目负责人名称
    function GetXMPerson() {
        var Value = "";
        var ajaxUrl = app.postUrl + 'APPInstall/GetListWithTypeCode_UserJF';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data_, status, xhr) {
                Value = data_;
                console.log("项目负责人：" + JSON.parse(data_));
            }
        });
        return Value;
    }

    //加载安装区域
    function GetWHArea() {
        var Value = "";
        var ajaxUrl = app.postUrl + 'APPInstall/GetWHArea';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data_, status, xhr) {
                Value = data_;
                console.log("维护区域：" + JSON.parse(data_));
            }
        });
        return Value;
    }

    //加载设备
    function GetSB() {
        //加载字典设备名称
        app.f7.request({
            url: app.postUrl + 'APPInstall/GetInstallSBNamebyID?id=' + GetInstallid,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data_, status, xhr) {
                var ddr = JSON.parse(data_)
                for (var k in ddr) {
                    console.log("设备" + ddr[k]["value"]);
                    //下拉框加载
                    $("#CKSimEquipment").append("<option value='" + ddr[k]["value"] + "'>" + ddr[k]["value"] + "</option>");
                }
            }
        });
    }

    //加载是否收款联动
    function SFSKLD() {
        var dda = $("#CollectionOrNot").val();
        //alert(dda);
        if (dda == "是") {
            $("#Money").css('display', '');
            $("#UncollectedYY").css('display', 'none');
        } else if (dda == "否") {
            $("#Money").css('display', 'none');
            $("#UncollectedYY").css('display', '');
        }
    }

    //加载未收款原因
    function GetUncollectedReason() {
        var Value = "";
        var ajaxUrl = app.postUrl + 'APPInstall/GetUncollectedReason';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data_, status, xhr) {
                Value = data_;
                console.log("未收款原因：" + JSON.parse(data_));
            }
        });
        return Value;
    }



    //add常规配件------------------------------------------------------
    function GetCGPJ() {
        //alert("主键id:"+GetInstallid);
        console.log("点击常规配件");
        var tables = $('#CGPJ_DIV');
        var addtr = $("<li class='item-content item-input rep' id='LI" + numCGPJ + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>常规配件</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<input id='CGPJID" + numCGPJ + "' name='CGPJID_' style='display:none'/>" +
            "<select id= 'RegularAccessories" + numCGPJ + "' name = 'RegularAccessories_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input style='text-align:center' id = 'RegularAccessoriesNumber" + numCGPJ + "' name = 'RegularAccessoriesNumber_' type = 'number' value='1' placeholder ='数量' value=''>" +
            "<input type='button' id='RmoverCGPJ" + numCGPJ + "' name='rmlink_CGPJ'  value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        //拼接加载下拉框字典
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallCGPJPartsNamebyID?id=' + GetInstallid;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {
                    console.log("拼多多" + numCGPJ + data[i]["value"]);
                    $("#RegularAccessories" + numCGPJ).append("<option selected value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numCGPJ += 1;
            },

        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_CGPJ]").unbind().click(function () {
            //将LI移除
            $(this).parent().parent().remove();
        })
    }

    //add摄像头配件------------------------------------------------------
    function GetSXTPJ() {
        console.log("点击摄像头配件");
        var tables = $('#SXTPJ_DIV');
        var addtr = $("<li class='item-content item-input rep_SXT' id='LI" + numSXTPJ + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>摄像头配件</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<input id='SXTPJID" + numSXTPJ + "' name='SXTPJID_' style='display:none'/>" +
            "<select id= 'CameraAccessories" + numSXTPJ + "' name = 'CameraAccessories_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input style='text-align:center' id = 'CameraAccessoriesNumber" + numSXTPJ + "' name = 'CameraAccessoriesNumber_' type = 'number' value='1' placeholder ='数量' value=''>" +
            "<input type='button' name='rmlink_SXTPJ' value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        //拼接加载下拉框字典
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallSXTPJPartsNamebyID?id=' + GetInstallid;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {
                    console.log("摄像头拼多多" + numSXTPJ + data[i]["value"]);
                    $("#CameraAccessories" + numSXTPJ).append("<option selected value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numSXTPJ += 1;
            },
        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_SXTPJ]").unbind().click(function () {
            //将LI移除
            $(this).parent().parent().remove();
        })
    }

    //add存储配件------------------------------------------------------
    function GetCCPJ() {
        console.log("点击存储配件");
        var tables = $('#CCPJ_DIV');
        var addtr = $("<li class='item-content item-input rep_CC' id='LI" + numCCPJ + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>存储配件</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<input id='CCPJID" + numCCPJ + "' name='CCPJID_' style='display:none'/>" +
            "<select id= 'StorageAccessories" + numCCPJ + "' name = 'StorageAccessories_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input style='text-align:center' id = 'StorageAccessoriesNumber" + numCCPJ + "' name = 'StorageAccessoriesNumber_' type = 'number' value='1' placeholder ='数量' value=''>" +
            "<input type='button' name='rmlink_CCPJ' value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        //拼接加载下拉框字典
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallCCPJPartsNamebyID?id=' + GetInstallid;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {
                    console.log("存储拼多多" + numCCPJ + data[i]["typeName"]);
                    $("#StorageAccessories" + numCCPJ).append("<option selected value='" + data[i]["typeName"] + "'>" + data[i]["typeName"] + "</option>");
                }
                numCCPJ += 1;
            },
        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_CCPJ]").unbind().click(function () {
            //将LI移除(parent().parent()为上一级的上一级)
            $(this).parent().parent().remove();
        })

    }

    //add安装人
    function GetAZR() {
        console.log("点击加载安装人...");
        var tables = $('#AZR_DIV');
        var addtr = $("<li class='item-content item-input rep_AZR' id='LI" + numAZR + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>安装人</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<select id= 'InstallersPeople" + numAZR + "' name = 'InstallersPeople_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input type='button' name='rmlink_AZR' value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);


        //拼接加载下拉框数据
        var ajaxUrl = app.postUrl + 'APPInstall/GetAllJF';
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                console.log("数据：" + data);
                for (var i = 0; i < data.length; i++) {

                    console.log("安装人拼多多" + numAZR + data[i]["value"]);
                    $("#InstallersPeople" + numAZR).append("<option value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numAZR += 1;
            },
        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_AZR]").unbind().click(function () {
            //将LI移除
            $(this).parent().parent().remove();
        })

    }

    //---------------------------------------------------------------------
    //结单
    function saveOverInstall() {
        var jfsfwcaz = $("#JFSFWCAZ").val();//技术是否完成
        var ddr = $("#XMPerson").val();
        var car = $("#CarNum").val();
        var FrameNumber = $("#FrameNumber").val();//车架号
        var EquipmentID = $("#EquipmentID").val();

        //校验是否收款
        var dda = $("#CollectionOrNot").val();
        var ddb = $("#AmountCollected").val();
        var ddc = $("#UncollectedReason").val();
        console.log("A" + dda);
        console.log("B" + ddb);
        console.log("C" + ddc);

        if (car == "" && FrameNumber == "")
        {
            app.f7.dialog.alert("车牌或车架号不能为空");
        } else if (EquipmentID == null)
        {
            app.f7.dialog.alert("设备ID不能为空");
        } else if (dda == null) {
            app.f7.dialog.alert("请选择是否收款");
        }
        else if (dda == "是" && (ddb == "" || ddb == 0))
        {
            //金额不可为空
            app.f7.dialog.alert("金额不可为空...");
        } else if (dda == "否" && ddc == "")
        {
            //原因不可为空
            app.f7.dialog.alert("未收款原因不可为空...");

        } else if (jfsfwcaz == "未完成")
        {
            app.f7.dialog.alert("当前技术未完成，无法结单...");
        } else {
            app.f7.dialog.confirm('您确定结单吗?', '系统提示',
                function () {
                    //点击确定执行的代码
                    console.log();

                    //【常规配件拼接】
                    var CGPJ_ID = [];
                    var state = [];
                    var stateNum = [];
                    $("input[name='CGPJID_']").each(function () {
                        CGPJ_ID.push($(this).val());
                    })
                    $("select[name='RegularAccessories_']").each(function () {
                        state.push($(this).val());
                    })
                    $("input[name='RegularAccessoriesNumber_']").each(function () {
                        stateNum.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_ID = CGPJ_ID.toString();
                    var Stringarr_box = state.toString();
                    var StringarrNum_box = stateNum.toString();
                    $("#RegularAccessoriesID").val(Stringarr_ID);
                    $("#RegularAccessories").val(Stringarr_box);
                    $("#RegularAccessoriesNumber").val(StringarrNum_box);
                    console.log("常规配件：ID" + Stringarr_ID + "名称：" + Stringarr_box + "数量：" + StringarrNum_box);

                    //【摄像头配件】
                    var SXTPJ_ID = [];
                    var state_SXTPJ = [];
                    var stateNum_SXTPJ = [];
                    $("input[name='SXTPJID_']").each(function () {
                        SXTPJ_ID.push($(this).val());
                    })
                    $("select[name='CameraAccessories_']").each(function () {
                        state_SXTPJ.push($(this).val());
                    })
                    $("input[name='CameraAccessoriesNumber_']").each(function () {
                        stateNum_SXTPJ.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_SXTID = SXTPJ_ID.toString();
                    var Stringarr_box_SXTPJ = state_SXTPJ.toString();
                    var StringarrNum_box_SXTPJ = stateNum_SXTPJ.toString();
                    $("#CameraAccessoriesID").val(Stringarr_SXTID);
                    $("#CameraAccessories").val(Stringarr_box_SXTPJ);
                    $("#CameraAccessoriesNumber").val(StringarrNum_box_SXTPJ);
                    console.log("摄像头配件：ID" + Stringarr_SXTID + "名称：" + Stringarr_box_SXTPJ + "数量：" + StringarrNum_box_SXTPJ);

                    //【存储配件】
                    var CCPJ_ID = [];
                    var state_CCPJ = [];
                    var stateNum_CCPJ = [];
                    $("input[name='CCPJID_']").each(function () {
                        CCPJ_ID.push($(this).val());
                    })
                    $("select[name='StorageAccessories_']").each(function () {
                        state_CCPJ.push($(this).val());
                    })
                    $("input[name='StorageAccessoriesNumber_']").each(function () {
                        stateNum_CCPJ.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_CCID = CCPJ_ID.toString();
                    var Stringarr_box_CCPJ = state_CCPJ.toString();
                    var StringarrNum_box_CCPJ = stateNum_CCPJ.toString();
                    $("#StorageAccessoriesID").val(Stringarr_CCID);
                    $("#StorageAccessories").val(Stringarr_box_CCPJ);
                    $("#StorageAccessoriesNumber").val(StringarrNum_box_CCPJ);
                    console.log("存储配件：ID" + Stringarr_CCID + "名称：" + Stringarr_box_CCPJ + "数量：" + StringarrNum_box_CCPJ);


                    //【结单时安装人不能为空】
                    var Stringarr_box_AZR = [];
                    $("select[name='InstallersPeople_']").each(function () {
                        Stringarr_box_AZR.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_AZR = Stringarr_box_AZR.toString();
                    $("#InstallersPeople").val(Stringarr_AZR);
                    console.log("安装人：" + Stringarr_AZR);

                    if (Stringarr_AZR == "") {//校验安装人是否为空（为空不能保存）
                        app.f7.dialog.alert("请选择安装人员...");
                    } else {
                        var ajaxUrl = app.postUrl + 'APPInstall/UpAddSetOver';
                        app.f7.request({
                            url: ajaxUrl,
                            data: $("#InstallAddForm").serialize(),
                            method: "Post",
                            async: false,//必须要同步，而不是异步
                            error: function (xhr, status) {
                                app.f7.alert(status);
                            },
                            success: function (data, status, xhr) {
                                console.log(data);
                                if (data > 0) {
                                    app.f7.dialog.alert("【" + ddr + "】" + "结单成功！");
                                    //修改成功后返回上级页面
                                    //------------修改成功后返回上级页面------------

                                    //获取当前日期
                                    var date = new Date();
                                    var year = date.getFullYear(); //获取年 
                                    var month = date.getMonth() + 1;//获取月  
                                    var day = date.getDate(); //获取当日
                                    var time = year + "-" + month + "-" + day; //组合时间   alert("当前日期："+time);

                                    //将日期转换为时间戳
                                    var unixTimestamp = Date.parse(new Date(time));
                                    unixTimestamp = unixTimestamp / 1000;
                                    var Installlevel = "立即";

                                    //带参数转跳
                                    app.mainView.router.navigate({
                                        name: 'InstallList',
                                        params: {
                                            Installlevel: Installlevel,
                                            Sameday: unixTimestamp
                                        },
                                    });
                                    //------------------------------------------------
                                } else {
                                    app.f7.dialog.alert("结单失败!");//提示框
                                }
                            }
                        });
                    }

                },
                function () {
                    //点击取消时执行的代码
                    app.f7.dialog.alert('shibai');
                    return;
                }
            );

        }
    }

    //修改提交Edit
    function saveInstall(inputValues) {
        console.log("项目负责人进入修改事件-----------------------------");

        //【常规配件拼接】
        var CGPJ_ID = [];
        var state = [];
        var stateNum = [];
        $("input[name='CGPJID_']").each(function () {
            CGPJ_ID.push($(this).val());
        })
        $("select[name='RegularAccessories_']").each(function () {
            state.push($(this).val());
        })
        $("input[name='RegularAccessoriesNumber_']").each(function () {
            stateNum.push($(this).val());
        })
        //数组转字符串
        var Stringarr_ID = CGPJ_ID.toString();
        var Stringarr_box = state.toString();
        var StringarrNum_box = stateNum.toString();
        $("#RegularAccessoriesID").val(Stringarr_ID);
        $("#RegularAccessories").val(Stringarr_box);
        $("#RegularAccessoriesNumber").val(StringarrNum_box);
        console.log("常规配件：ID" + Stringarr_ID + "名称：" + Stringarr_box + "数量：" + StringarrNum_box);

        //【摄像头配件】
        var SXTPJ_ID = [];
        var state_SXTPJ = [];
        var stateNum_SXTPJ = [];
        $("input[name='SXTPJID_']").each(function () {
            SXTPJ_ID.push($(this).val());
        })
        $("select[name='CameraAccessories_']").each(function () {
            state_SXTPJ.push($(this).val());
        })
        $("input[name='CameraAccessoriesNumber_']").each(function () {
            stateNum_SXTPJ.push($(this).val());
        })
        //数组转字符串
        var Stringarr_SXTID = SXTPJ_ID.toString();
        var Stringarr_box_SXTPJ = state_SXTPJ.toString();
        var StringarrNum_box_SXTPJ = stateNum_SXTPJ.toString();
        $("#CameraAccessoriesID").val(Stringarr_SXTID);
        $("#CameraAccessories").val(Stringarr_box_SXTPJ);
        $("#CameraAccessoriesNumber").val(StringarrNum_box_SXTPJ);
        console.log("摄像头配件：ID" + Stringarr_SXTID + "名称：" + Stringarr_box_SXTPJ + "数量：" + StringarrNum_box_SXTPJ);

        //【存储配件】
        var CCPJ_ID = [];
        var state_CCPJ = [];
        var stateNum_CCPJ = [];
        $("input[name='CCPJID_']").each(function () {
            CCPJ_ID.push($(this).val());
        })
        $("select[name='StorageAccessories_']").each(function () {
            state_CCPJ.push($(this).val());
        })
        $("input[name='StorageAccessoriesNumber_']").each(function () {
            stateNum_CCPJ.push($(this).val());
        })
        //数组转字符串
        var Stringarr_CCID = CCPJ_ID.toString();
        var Stringarr_box_CCPJ = state_CCPJ.toString();
        var StringarrNum_box_CCPJ = stateNum_CCPJ.toString();
        $("#StorageAccessoriesID").val(Stringarr_CCID);
        $("#StorageAccessories").val(Stringarr_box_CCPJ);
        $("#StorageAccessoriesNumber").val(StringarrNum_box_CCPJ);
        console.log("存储配件：ID" + Stringarr_CCID + "名称：" + Stringarr_box_CCPJ + "数量：" + StringarrNum_box_CCPJ);

        //【安装人】
        var Stringarr_box_AZR = [];
        $("select[name='InstallersPeople_']").each(function () {
            Stringarr_box_AZR.push($(this).val());
        })
        //数组转字符串
        var Stringarr_AZR = Stringarr_box_AZR.toString();
        $("#InstallersPeople").val(Stringarr_AZR);
        console.log("安装人：" + Stringarr_AZR);

        //校验是否收款
        var dda = $("#CollectionOrNot").val();
        var ddb = $("#AmountCollected").val();
        var ddc = $("#UncollectedReason").val();
        console.log("A" + dda);
        console.log("B" + ddb);
        console.log("C" + ddc);

        var car = $("#CarNum").val();//车牌
        var FrameNumber = $("#FrameNumber").val();//车架号
        var EquipmentID = $("#EquipmentID").val();
        debugger;
        if (car == "" && FrameNumber == "") {
            app.f7.dialog.alert("车牌或车架号不能为空");
        }else if (EquipmentID == null) {
            app.f7.dialog.alert("设备ID不能为空");
        } else if (dda == null) {
            app.f7.dialog.alert("请选择是否收款");
        }
        else if (dda == "是" && (ddb == "" || ddb == 0)) {
            //金额不可为空
            app.f7.dialog.alert("金额不可为空...");
        } else if (dda == "否" && ddc == "") {
            //原因不可为空
            app.f7.dialog.alert("未收款原因不可为空...");

        } else {

            //取到form表单的数据
            console.log("取到表单数据:" + $("#InstallAddForm").serialize());
            var ajaxUrl = app.postUrl + 'APPInstall/AddNewCKSimInfo';
            app.f7.request({
                url: ajaxUrl,
                data: $("#InstallAddForm").serialize(),
                method: "Post",
                async: false,//必须要同步，而不是异步
                error: function (xhr, status) {
                    app.f7.dialog.alert(status);
                },
                success: function (data, status, xhr) {
                    console.log("项目负责人修改成功" + data);

                    if (data > 0) {
                        app.f7.dialog.alert("新建成功!");//提示框

                        //------------修改成功后返回上级页面------------
                        //获取当前日期
                        var date = new Date();
                        var year = date.getFullYear(); //获取年 
                        var month = date.getMonth() + 1;//获取月  
                        var day = date.getDate(); //获取当日
                        var time = year + "-" + month + "-" + day; //组合时间   alert("当前日期："+time);

                        //将日期转换为时间戳
                        var unixTimestamp = Date.parse(new Date(time));
                        unixTimestamp = unixTimestamp / 1000;
                        var Installlevel = "立即";

                        //带参数转跳
                        app.mainView.router.navigate({
                            name: 'InstallList',
                            params: {
                                Installlevel: Installlevel,
                                Sameday: unixTimestamp
                            },
                        });
                        //------------------------------------------------
                    } else {
                        app.f7.dialog.alert("新建失败!");//提示框
                    }
                }
            });

        }
    }

    //左上角返回按钮（自定义按钮）:返回【安装列表】
    function BackToList() {
        console.log("点击返回安装列表");

        //获取当前日期
        var date = new Date();
        var year = date.getFullYear(); //获取年 
        var month = date.getMonth() + 1;//获取月  
        var day = date.getDate(); //获取当日
        var time = year + "-" + month + "-" + day; //组合时间   alert("当前日期："+time);

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(time));
        unixTimestamp = unixTimestamp / 1000;
        var Installlevel = "立即";

        //带参数转跳
        app.mainView.router.navigate({
            name: 'InstallList',
            params: {
                Installlevel: Installlevel,
                Sameday: unixTimestamp
            },
        });
    }

    //将数据返回
    return {
        init: init
    };
});