define(["app", "js/personalistMaintainprocess_Batch/personalistMaintainprocess_BatchView", "jquery"], function (app, personalistMaintainprocess_BatchView, $) {

    var $$ = Dom7;

    //定义点击按钮
    var bindings = [{
        //批量提交按钮
        element: '.MaintainData-batch-save-link',
        event: 'click',
        handler: saveBatchMaintainData
    },
    //是否认为破坏按钮
    {
        element: '.YNArtificialDestructionBtn',
        event: 'click',
        handler: GetYNArtificialDestruction
    },
    //是否更换配件
    {
        element: '.YNReplacementPartsBtn',
        event: 'click',
        handler: GetYNReplacementParts
    },
    //设备
    {
        element: '.Equipment',
        event: 'click',
        handler: GetShebei
    },
    //Sim
    {
        element: '.SIMCard',
        event: 'click',
        handler: GetSim
    },
    ];

    //初始化
    function init(query) {
        console.log("==========================================");
        console.log("批量结单页面初始化");
        console.log("完整query对象:", query);
        console.log("用户名id:" + app.user.id);

        // 从sessionStorage获取选中的数据
        var selectedData = [];
        try {
            var storedData = sessionStorage.getItem('batchMaintainSelectedCars');
            console.log("从sessionStorage获取的数据:", storedData);

            if (storedData) {
                selectedData = JSON.parse(storedData);
                console.log("解析后的selectedData数组:", selectedData);
                console.log("数组长度:", selectedData.length);

                // 清除sessionStorage中的数据，避免重复使用
                sessionStorage.removeItem('batchMaintainSelectedCars');
            } else {
                console.warn("警告: sessionStorage中没有找到选中的数据");
                // 尝试从URL参数获取（兼容旧方式）
                if (query.selectedData) {
                    console.log("尝试从URL参数获取数据");
                    var decodedData = decodeURIComponent(query.selectedData);
                    selectedData = JSON.parse(decodedData);
                }
            }
        } catch (e) {
            console.error("解析selectedData时出错:", e);
            console.error("错误详情:", e.message);
            console.error("堆栈:", e.stack);
        }

        if (!selectedData || selectedData.length === 0) {
            console.error("错误: selectedData为空或长度为0");
            app.f7.dialog.alert("未选择任何车辆，请返回重新选择！", function () {
                app.mainView.router.back();
            });
            return;
        }

        var selectedIds = selectedData.map(function (item) {
            return item.id;
        }).join(',');
        console.log("选中的ID列表:", selectedIds);

        var GetPartsInfo = GetPartsInfoList();
        var GetSBTypeList = GetSBType();

        console.log("准备渲染页面，selectedCars数量:", selectedData.length);
        personalistMaintainprocess_BatchView.render({
            selectedCars: selectedData,
            selectedIds: selectedIds,
            userId: app.user.id,
            bindings: bindings,//调用点击事件
            GetPartsInfoList: JSON.parse(GetPartsInfo),//配件信息
            GetSBTypeList: JSON.parse(GetSBTypeList),//配件信息设备下的设备种类
        });

        // 初始化车牌列表收起/展开功能
        initCarsListToggle();

    }

    //批量修改提交
    function saveBatchMaintainData(inputValues) {
        console.log("进入批量修改事件-----------------------------");

        var thisDriverTel = $("#thisDriverTel").val();
        var ProcessMess = $("#ProcessMess").val();
        console.log("维护情况：" + ProcessMess);

        //【表单校验】
        //维护情况不可为空
        if (ProcessMess == null || ProcessMess == "") {
            app.f7.dialog.alert("维护情况不可为空！");
            return;
        }

        // 询问用户是否确认提交
        app.f7.dialog.confirm("确认要批量提交选中的维护单吗？", function () {
            //选中的checkbox
            var obj = document.getElementsByName("PartsInfoValue");
            var check_val = [];
            for (k in obj) {
                if (obj[k].checked) {
                    check_val.push(obj[k].value);
                }
            }
            //将选中的checkbox赋值给隐藏标签
            $("#PartsInfo").val(check_val);
            console.log("选中的checkbox：" + $("#PartsInfo").val());

            //取到form表单的数据
            var formData = $("#BatchMaintainDataForm").serialize();
            console.log("取到表单数据:" + formData);

            // 确保参数名称与后端匹配
            var ajaxUrl = app.postUrl + 'AppMaintainData/BatchUpdataMaintaindataList';
            console.log("接口API:" + ajaxUrl);

            // 显示加载中
            app.f7.preloader.show();

            app.f7.request({
                url: ajaxUrl,
                data: formData,
                method: "Post",
                async: false,//必须要同步，而不是异步
                error: function (xhr, status) {
                    app.f7.preloader.hide();
                    app.f7.alert(status);
                },
                success: function (data, status, xhr) {
                    app.f7.preloader.hide();
                    console.log(data);
                    if (data > 0) {
                        // 提交成功后标记列表需要刷新
                        sessionStorage.setItem('needRefreshPersonalistMaintain', '1');
                        app.f7.dialog.alert("批量修改成功!", function () {
                            //修改成功后返回上级页面并刷新上一列表
                            app.mainView.router.back();
                            setTimeout(function () {
                                try {
                                    if (app.mainView && app.mainView.router && app.mainView.router.refreshPage) {
                                        app.mainView.router.refreshPage();
                                    } else {
                                        // 兜底：重新加载当前地址
                                        window.location.reload();
                                    }
                                } catch (e) {
                                    console.error("刷新列表时出错:", e);
                                    window.location.reload();
                                }
                            }, 300);
                        });
                    } else {
                        app.f7.dialog.alert("批量修改失败!");//提示框
                    }
                }
            });
        });
    }

    //加载配件信息
    function GetPartsInfoList() {
        console.log("获取配件信息");
        var GetInfo = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetPartsInfo';

        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log(data);
                GetInfo = data;
            }
        });
        return GetInfo;
    }

    //加载配件信息下设备的-设备种类
    function GetSBType() {
        console.log("设备种类");
        var GetShebiType = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetSBType';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log(data);
                GetShebiType = data;
            }
        });
        return GetShebiType;
    }

    //页面js存放处_____________________________________________________

    //是否人为破坏按钮事件
    function GetYNArtificialDestruction() {
        console.log("是否人为破坏按钮事件");
        var t1 = document.getElementById('t1');
        var aFruit = document.getElementsByName("YNArtificialDestruction");

        var check_val = [];
        for (k in aFruit) {
            if (aFruit[k].checked)
                //console.log(aFruit[k].value);
                if (aFruit[k].value == "是") {
                    //app.f7.dialog.alert(aFruit[k].value);
                    t1.style.display = '';
                } else {
                    //app.f7.dialog.alert(aFruit[k].value);
                    t1.style.display = 'none';
                }
        }

    }

    //是否更换配件
    function GetYNReplacementParts() {
        console.log("是否更换配件按钮事件");
        var s1 = document.getElementById('s1');
        var myid = document.getElementById('myid');
        var myid1 = document.getElementById('myid1');

        var aFruit = document.getElementsByName("YNReplacementParts");
        var check_val = [];
        for (k in aFruit) {
            if (aFruit[k].checked)
                //console.log(aFruit[k].value);
                if (aFruit[k].value == "是") {
                    //app.f7.dialog.alert(aFruit[k].value);
                    s1.style.display = '';
                } else {
                    //app.f7.dialog.alert(aFruit[k].value);
                    s1.style.display = 'none';
                    myid.style.display = 'none';
                    myid1.style.display = 'none';
                }
        }
    }

    //设备按钮事件
    function GetShebei() {
        console.log("选择设备按钮事件");
        var isChecked = $('#Equipment').prop('checked');//是否选中
        console.log(isChecked);
        if (isChecked == true) {
            $("#myid").show();
        } else {
            $("#myid").hide();
        }
    }

    //Sim按钮事件
    function GetSim() {
        console.log("选择Sim按钮事件");
        var isChecked = $('#SIMCard').prop('checked');//是否选中
        console.log(isChecked);
        if (isChecked == true) {
            $("#myid1").show();
        } else {
            $("#myid1").hide();
        }
    }

    //车牌列表收起/展开功能
    function initCarsListToggle() {
        var toggleBtn = $('#toggleCarsList');
        var container = $('#carsListContainer');
        var isExpanded = true;

        if (toggleBtn.length && container.length) {
            // 如果车辆数量少于等于3辆，隐藏收起按钮
            var carCount = container.find('li.item-content').length;
            if (carCount <= 3) {
                toggleBtn.hide();
                container.css('max-height', 'none');
                return;
            }

            // 添加自定义滚动条样式（如果浏览器支持）
            container.css({
                'scrollbar-width': 'thin',
                'scrollbar-color': '#c0c0c0 #f0f0f0'
            });

            toggleBtn.on('click', function (e) {
                e.preventDefault();
                if (isExpanded) {
                    // 收起
                    container.slideUp(200);
                    toggleBtn.text('展开');
                    isExpanded = false;
                } else {
                    // 展开
                    container.slideDown(200);
                    toggleBtn.text('收起');
                    isExpanded = true;
                }
            });
        }
    }

    //将数据返回
    return {
        init: init
    };
});
