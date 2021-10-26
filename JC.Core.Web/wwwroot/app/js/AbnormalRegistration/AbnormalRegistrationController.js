define(["app", "js/AbnormalRegistration/AbnormalRegistrationView", "js/AbnormalRegistration/AbnormalRegistrationModel", "jquery", "/js/plugins/webuploader/webuploader.min.js"], function (app, AbnormalRegistrationView, AbnormalRegistration, $, webuploader) {

    var $$ = Dom7;

    //照片
    var photo = null;
    var photoarr = [];

    

    //定义点击按钮
    var bindings = [{
        //更新Update按钮
        element: '.AbnormalRegistration-save-link',
        event: 'click',
        handler: saveAbnormalRegistration
    },
    {
        //复选框
        element: '.radio-link',
        event: 'click',
        handler: switchItem3
    },
    {
        //选择时间
        element: '.GetTimeBtn',
        event: 'click',
        handler: GetTime
    },
    {
        //上传图片
        element: '.uploadimage',
        event: 'change',
        handler: upload
    },
    //{
    //    //上传图片
    //    element: '.picker',
    //    event: 'click',
    //    handler: uploadImg
    //},
];

    //初始化
    function init(query) {
        console.log("接收维护跟进表id:" + query.MaintainDataID);


        var carandtype = GetCarandType(query.MaintainDataID);

        var ddr = GetKHYCQK();
        var ddt = GetNBYCQK();

        AbnormalRegistrationView.render({
            CarAndType: JSON.parse(carandtype),
            userId: app.user.id,
            bindings: bindings,//调用点击事件
            HKAbnormalSituation: JSON.parse(ddr),
            NBAbnormalSituation: JSON.parse(ddt),
        });
        uploadImg();
    }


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
            $("#Image").each(function () {  //使用foreach 循环 地址
                arr.push(imgurl);   //地址追加进数组
            });
            $("#Image").val(arr); //将地址写入到form表单
            var reg = new RegExp(',', "g");
            $("#Image").val($("#Image").val().replace(reg, "|"));
            console.log($("#Image").val());
            console.log($("#Image").val().replace(reg, "|"));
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
            $("#Image").val(arr); //将地址写入到form表单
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

    //获取车牌和故障类型
    function GetCarandType(MaintainDataID) {
        var GetCarAndType = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetCarandType?MaintainDataID=' + MaintainDataID;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {

                GetCarAndType = data;
                //console.log("获取车牌:" + GetCarAndType);
                //console.log("获取故障类型:" + data_.abnormalType);

            }
        });
        return GetCarAndType;
    }

    //新增提交Add
    function saveAbnormalRegistration(inputValues) {
        console.log("车辆异常记录添加事件...");

        var AbnormalType = $('input:radio[name="AbnormalType"]:checked').val();//选中异常类型

        console.log("异常类型：" + AbnormalType);
        if (AbnormalType == undefined) {
            app.f7.dialog.alert("请选择异常类型");
        } else {
            //F7跨域调用接口写法
            var ajaxUrl = app.postUrl + 'AppMaintainData/AddAbnormalRecord';

            var AbnormalSituation = $('input:radio[name="AbnormalSituation"]:checked').val();//选中异常情况
            var formdata = $("#AbnormalRegistrationForm").serialize() + "&Image=" + $("#Image").val();
            if (AbnormalType == "客户") {
                console.log("客户异常情况：" + AbnormalSituation);
                if (AbnormalSituation == undefined || AbnormalSituation == "没按时到达地点" || AbnormalSituation == "配件不齐全" || AbnormalSituation == "型号不匹配" || AbnormalSituation == "车坏" || AbnormalSituation == "技术故障难点") {
                    app.f7.dialog.alert("请选择客户异常情况");
                } else {
                    console.log("通过！");

                    app.f7.request({
                        url: ajaxUrl,
                        data: formdata,
                        method: "Post",
                        async: false,//必须要同步，而不是异步
                        error: function (xhr, status) {
                            app.f7.alert(status);
                        },
                        success: function (data, status, xhr) {
                            console.log(data);
                            //var jsonobj=JSON.parse(data);
                            //app.f7.alert(jsonobj.message);
                            if (data > 0) {
                                app.f7.dialog.alert("新增成功!");//提示框
                            } else {
                                app.f7.dialog.alert("新增失败!");//提示框
                            }
                        }
                    });
                }
            } else if (AbnormalType == "自己内部") {
                console.log("自己内部异常情况：" + AbnormalSituation);
                if (AbnormalSituation == undefined || AbnormalSituation == "过保修期" || AbnormalSituation == "司机不配合" || AbnormalSituation == "客户不接电话" || AbnormalSituation == "没钥匙" || AbnormalSituation == "车在修理" || AbnormalSituation == "车被扣了" || AbnormalSituation == "车没电") {
                    app.f7.dialog.alert("请选内部异常情况");
                } else {
                    console.log("通过！");

                    app.f7.request({
                        url: ajaxUrl,
                        data: formdata,
                        method: "Post",
                        async: false,//必须要同步，而不是异步
                        error: function (xhr, status) {
                            app.f7.alert(status);
                        },
                        success: function (data, status, xhr) {
                            console.log(data);
                            //var jsonobj=JSON.parse(data);
                            //app.f7.alert(jsonobj.message);
                            if (data > 0) {
                                app.f7.dialog.alert("新增成功!");//提示框
                            } else {
                                app.f7.dialog.alert("新增失败!");//提示框
                            }
                        }
                    });
                }
            }
        }


        console.log("取到Add表单数据:" + $("#AbnormalRegistrationForm").serialize());
        console.log("日期" + $("#NexTimeOfAppointment").val());



    }

    //页面js存放处_____________________________________________________

    //异常类型点击事件
    function switchItem3() {
        console.log("进入复选框");
        var t2 = document.getElementById('t2');
        var t3 = document.getElementById('t3');
        var aFruit = document.getElementsByName("AbnormalType");

        var check_val = [];
        for (k in aFruit) {
            if (aFruit[k].checked)
                //console.log(aFruit[k].value);
                if (aFruit[k].value == "客户") {
                    //app.f7.dialog.alert(aFruit[k].value);
                    t2.style.display = '';
                    t3.style.display = 'none';
                } else {
                    //app.f7.dialog.alert(aFruit[k].value);
                    t2.style.display = 'none';
                    t3.style.display = '';
                }
        }
    }

    //客户异常情况加载
    function GetKHYCQK() {
        console.log("客户异常情况加载");
        var data_ = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetAbnormalSituation';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                data_ = data;
                //console.log("客户加载:" + data);
            }
        });
        return data_;
    }

    //自己内部长情况加载
    function GetNBYCQK() {
        console.log("自己内部异常情况加载");
        var data_ = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetAbnormalSituationNB';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                data_ = data;
                //console.log("客户加载:" + data);
            }
        });
        return data_;
    }

    //选择时间-控件事件
    function GetTime() {
        console.log("进入日期点击");
        //      var calendarModal = app.f7.calendar.create({
        //          inputEl: '#NexTimeOfAppointment',
        //          openIn: 'customModal',
        //          header: false,//顶部title
        //          footer: true,//确定按钮
        //});

    }

    //上传图片
    function upload(upload_id, preview_id) {
        upload_id = '#Image';
        preview_id = '#customer_image';
        var fileName = $('#Image').val();
        debugger
        var $upload = document.querySelector(upload_id);
        var $preview = document.querySelector(preview_id);
        var arr = $upload.files;
        var b = 0;
        for (var a = 0; a < arr.length; a++)
        {
            var file = $upload.files[a];
            var reader = new FileReader();
            reader.readAsDataURL(file);
            reader.onload = function (e) {
                //获取照片,并设置给预览div呈现
                photoarr[b] = e.target.result;
                b++;
                var yuansu = '<img class="lazy lazy-fade-in" id="customer_image" style = "width:80%;text-align:center;" src = "' + e.target.result+'" >';
                $('#imgview').append(yuansu);
                photo = e.target.result //获取图片内容：base64字符串
                //$preview.setAttribute("src", photo);
            };
        }
        
    };



    //将数据返回
    return {
        init: init
    };
});