define(["app", "js/AbnormalRegistration/AbnormalRegistrationView", "js/AbnormalRegistration/AbnormalRegistrationModel", "jquery"], function (app, AbnormalRegistrationView, AbnormalRegistration, $) {

    var $$ = Dom7;

    //照片
    var photo = null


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
            var formdata = $("#AbnormalRegistrationForm").serialize() + "&Image=" + photo;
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
                        data: $("#AbnormalRegistrationForm").serialize(),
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
        debugger
        var $upload = document.querySelector(upload_id);
        var $preview = document.querySelector(preview_id);
        var file = $upload.files[0];
        var reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = function (e) {
            //获取照片,并设置给预览div呈现
            photo = e.target.result //获取图片内容：base64字符串
            $preview.setAttribute("src", photo);
        };
    };



    //将数据返回
    return {
        init: init
    };
});